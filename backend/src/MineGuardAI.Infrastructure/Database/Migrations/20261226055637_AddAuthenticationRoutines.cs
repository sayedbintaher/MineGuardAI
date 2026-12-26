using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MineGuardAI.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthenticationRoutines : Migration
    {
        /// <inheritdoc />
        protected override void Up(
    MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
        CREATE FUNCTION public.fn_rotate_refresh_token
        (
            p_current_token_hash TEXT,
            p_new_token_id UUID,
            p_new_token_hash TEXT
        )
        RETURNS SETOF public.refresh_tokens
        LANGUAGE plpgsql
        AS $$
        DECLARE
            v_user_id UUID;
            v_user_active BOOLEAN;
            v_token public.refresh_tokens%ROWTYPE;
            v_now TIMESTAMPTZ;
        BEGIN
            -- Find the owner of the presented token.
            SELECT rt.user_id
            INTO v_user_id
            FROM public.refresh_tokens rt
            WHERE rt.token_hash = p_current_token_hash;

            IF NOT FOUND THEN
                RETURN;
            END IF;

            -- Serialize all session operations for this user.
            SELECT u.is_active
            INTO v_user_active
            FROM public.users u
            WHERE u.id = v_user_id
            FOR UPDATE;

            IF NOT FOUND THEN
                RETURN;
            END IF;

            -- Reload token state after obtaining the lock.
            SELECT rt.*
            INTO v_token
            FROM public.refresh_tokens rt
            WHERE rt.token_hash = p_current_token_hash;

            IF NOT FOUND THEN
                RETURN;
            END IF;

            v_now := clock_timestamp();

            -- A previously rotated token has been reused.
            IF v_token.revoked_at IS NOT NULL THEN

                IF v_token.replaced_by_token_id IS NOT NULL THEN

                    UPDATE public.refresh_tokens rt
                    SET revoked_at =
                        GREATEST(v_now, rt.created_at)
                    WHERE rt.user_id = v_user_id
                      AND rt.family_id = v_token.family_id
                      AND rt.revoked_at IS NULL;

                END IF;

                RETURN;
            END IF;

            -- Reject disabled accounts.
            IF NOT v_user_active THEN

                UPDATE public.refresh_tokens rt
                SET revoked_at =
                    GREATEST(v_now, rt.created_at)
                WHERE rt.user_id = v_user_id
                  AND rt.family_id = v_token.family_id
                  AND rt.revoked_at IS NULL;

                RETURN;
            END IF;

            -- Reject expired sessions.
            IF v_token.expires_at <= v_now THEN
                RETURN;
            END IF;

            -- Create the replacement token.
            -- Retain the original session expiry.
            INSERT INTO public.refresh_tokens
            (
                id,
                user_id,
                token_hash,
                family_id,
                created_at,
                expires_at
            )
            VALUES
            (
                p_new_token_id,
                v_token.user_id,
                p_new_token_hash,
                v_token.family_id,
                v_now,
                v_token.expires_at
            );

            -- Revoke the previous token and link its replacement.
            UPDATE public.refresh_tokens rt
            SET
                revoked_at =
                    GREATEST(v_now, rt.created_at),

                replaced_by_token_id =
                    p_new_token_id

            WHERE rt.id = v_token.id;

            -- Return the new session record.
            RETURN QUERY
            SELECT rt.*
            FROM public.refresh_tokens rt
            WHERE rt.id = p_new_token_id;

        END;
        $$;
        """);

            migrationBuilder.Sql("""
        CREATE FUNCTION public.fn_revoke_refresh_session
        (
            p_token_hash TEXT
        )
        RETURNS VOID
        LANGUAGE plpgsql
        AS $$
        DECLARE
            v_user_id UUID;
            v_family_id UUID;
            v_now TIMESTAMPTZ;
        BEGIN
            SELECT rt.user_id, rt.family_id
            INTO v_user_id, v_family_id
            FROM public.refresh_tokens rt
            WHERE rt.token_hash = p_token_hash;

            IF NOT FOUND THEN
                RETURN;
            END IF;

            -- Acquire the same lock used during rotation.
            PERFORM 1
            FROM public.users u
            WHERE u.id = v_user_id
            FOR UPDATE;

            IF NOT FOUND THEN
                RETURN;
            END IF;

            v_now := clock_timestamp();

            UPDATE public.refresh_tokens rt
            SET revoked_at =
                GREATEST(v_now, rt.created_at)
            WHERE rt.user_id = v_user_id
              AND rt.family_id = v_family_id
              AND rt.revoked_at IS NULL;

        END;
        $$;
        """);
        }

        /// <inheritdoc />
        protected override void Down(
    MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
        DROP FUNCTION IF EXISTS
            public.fn_revoke_refresh_session(TEXT);
        """);

            migrationBuilder.Sql("""
        DROP FUNCTION IF EXISTS
            public.fn_rotate_refresh_token(
                TEXT,
                UUID,
                TEXT
            );
        """);
        }
    }
}
