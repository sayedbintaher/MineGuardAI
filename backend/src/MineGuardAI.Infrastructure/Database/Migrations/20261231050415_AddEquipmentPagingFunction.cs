using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MineGuardAI.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentPagingFunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
        CREATE FUNCTION public.fn_get_equipment_paged
        (
            p_search TEXT,
            p_category_id UUID,
            p_status INTEGER,
            p_sort_by TEXT,
            p_sort_direction TEXT,
            p_page_size INTEGER,
            p_offset BIGINT
        )
        RETURNS TABLE
        (
            id UUID,
            category_id UUID,
            category_name TEXT,
            asset_code TEXT,
            name TEXT,
            serial_number TEXT,
            manufacturer TEXT,
            model TEXT,
            status INTEGER,
            operating_hours NUMERIC,
            has_specification BOOLEAN,
            created_at TIMESTAMPTZ,
            updated_at TIMESTAMPTZ
        )
        LANGUAGE plpgsql
        STABLE
        AS $$
        DECLARE
            v_sort_column TEXT;
            v_sort_direction TEXT;
        BEGIN
            -- Only predefined SQL columns can be used.
            v_sort_column :=
                CASE lower(p_sort_by)
                    WHEN 'name'
                        THEN 'e.name'

                    WHEN 'assetcode'
                        THEN 'e.asset_code'

                    WHEN 'categoryname'
                        THEN 'c.name'

                    WHEN 'status'
                        THEN 'e.status'

                    WHEN 'operatinghours'
                        THEN 'e.operating_hours'

                    WHEN 'createdat'
                        THEN 'e.created_at'

                    ELSE 'e.created_at'
                END;

            v_sort_direction :=
                CASE lower(p_sort_direction)
                    WHEN 'asc' THEN 'ASC'
                    ELSE 'DESC'
                END;

            RETURN QUERY EXECUTE format(
                $query$
                    SELECT
                        e.id,
                        e.category_id,
                        c.name::TEXT AS category_name,
                        e.asset_code::TEXT,
                        e.name::TEXT,
                        e.serial_number::TEXT,
                        e.manufacturer::TEXT,
                        e.model::TEXT,
                        e.status,
                        e.operating_hours::NUMERIC,

                        EXISTS
                        (
                            SELECT 1
                            FROM public.equipment_specifications es
                            WHERE es.equipment_id = e.id
                        ) AS has_specification,

                        e.created_at,
                        e.updated_at

                    FROM public.equipment e

                    INNER JOIN public.equipment_categories c
                        ON c.id = e.category_id

                    WHERE
                    (
                        $1 IS NULL

                        OR strpos(
                            lower(concat_ws(
                                ' ',
                                e.name,
                                e.asset_code,
                                e.serial_number,
                                e.manufacturer,
                                e.model,
                                c.name
                            )),
                            lower($1)
                        ) > 0
                    )
                    AND
                    (
                        $2 IS NULL
                        OR e.category_id = $2
                    )
                    AND
                    (
                        $3 IS NULL
                        OR e.status = $3
                    )

                    ORDER BY %s %s, e.id ASC

                    LIMIT $4
                    OFFSET $5
                $query$,

                v_sort_column,
                v_sort_direction
            )
            USING
                p_search,
                p_category_id,
                p_status,
                p_page_size,
                p_offset;

        END;
        $$;
        """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP FUNCTION IF EXISTS
                public.fn_get_equipment_paged(
                    TEXT,
                    UUID,
                    INTEGER,
                    TEXT,
                    TEXT,
                    INTEGER,
                    BIGINT
            );
        """);
        }
    }
}
