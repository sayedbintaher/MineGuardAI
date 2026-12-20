using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MineGuardAI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.CheckConstraint("ck_users_email_normalized", "email = lower(btrim(email))");
                    table.ForeignKey(
                        name: "FK_users_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "equipment_categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_equipment_categories", x => x.id);
                    table.ForeignKey(
                        name: "FK_equipment_categories_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_equipment_categories_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    family_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    replace_by_token_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refresh_tokens", x => x.id);
                    table.CheckConstraint("ck_refresh_tokens_expiration", "expires_at > created_at");
                    table.CheckConstraint("ck_refresh_tokens_revocation", "revoked_at IS NULL OR revoked_at >= created_at");
                    table.ForeignKey(
                        name: "FK_refresh_tokens_refresh_tokens_replace_by_token_id",
                        column: x => x.replace_by_token_id,
                        principalTable: "refresh_tokens",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "technicians",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    specialization = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_technicians", x => x.id);
                    table.ForeignKey(
                        name: "FK_technicians_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_technicians_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_technicians_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "equipment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    asset_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    serial_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    manufacturer = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    purchase_date = table.Column<DateOnly>(type: "date", nullable: true),
                    purchase_cost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    operating_hours = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_equipment", x => x.id);
                    table.CheckConstraint("ck_equipment_operating_hours", "operating_hours >= 0");
                    table.CheckConstraint("ck_equipment_purchase_cost", "purchase_cost IS NULL OR purchase_cost >= 0");
                    table.CheckConstraint("ck_equipment_status", "status IN (1, 2, 3, 4)");
                    table.ForeignKey(
                        name: "FK_equipment_equipment_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "equipment_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_equipment_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_equipment_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "equipment_specifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    engine_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    power_rating = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    fuel_type = table.Column<int>(type: "integer", nullable: true),
                    weight = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    max_operating_temperature = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: true),
                    additional_notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_equipment_specifications", x => x.id);
                    table.CheckConstraint("ck_specifications_fuel_type", "fuel_type IS NULL OR fuel_type IN (1, 2, 3, 4, 5)");
                    table.CheckConstraint("ck_specifications_power", "power_rating IS NULL OR power_rating > 0");
                    table.CheckConstraint("ck_specifications_weight", "weight IS NULL OR weight > 0");
                    table.ForeignKey(
                        name: "FK_equipment_specifications_equipment_equipment_id",
                        column: x => x.equipment_id,
                        principalTable: "equipment",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inspections",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    technician_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inspection_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    operating_hours = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    temperature = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: true),
                    vibration_level = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    condition = table.Column<int>(type: "integer", nullable: false),
                    findings = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspections", x => x.id);
                    table.CheckConstraint("ck_inspections_condition", "condition IN (1, 2, 3, 4)");
                    table.CheckConstraint("ck_inspections_operating_hours", "operating_hours >= 0");
                    table.CheckConstraint("ck_inspections_vibration", "vibration_level IS NULL OR vibration_level >= 0");
                    table.ForeignKey(
                        name: "FK_inspections_equipment_equipment_id",
                        column: x => x.equipment_id,
                        principalTable: "equipment",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inspections_technicians_technician_id",
                        column: x => x.technician_id,
                        principalTable: "technicians",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inspections_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inspections_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "maintenance_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    interval_days = table.Column<int>(type: "integer", nullable: false),
                    last_maintenance_date = table.Column<DateOnly>(type: "date", nullable: true),
                    next_maintenance_date = table.Column<DateOnly>(type: "date", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_maintenance_schedules", x => x.id);
                    table.CheckConstraint("ck_schedules_dates", "last_maintenance_date IS NULL\nOR next_maintenance_date > last_maintenance_date");
                    table.CheckConstraint("ck_schedules_interval", "interval_days > 0");
                    table.ForeignKey(
                        name: "FK_maintenance_schedules_equipment_equipment_id",
                        column: x => x.equipment_id,
                        principalTable: "equipment",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_maintenance_schedules_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_maintenance_schedules_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ai_recommendations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inspection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    risk_level = table.Column<int>(type: "integer", nullable: false),
                    summary = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    possible_causes = table.Column<string[]>(type: "text[]", nullable: false),
                    recommended_actions = table.Column<string[]>(type: "text[]", nullable: false),
                    suggested_priority = table.Column<int>(type: "integer", nullable: false),
                    model_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    generated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    generated_by = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_recommendations", x => x.id);
                    table.CheckConstraint("ck_ai_recommendations_priority", "suggested_priority IN (1, 2, 3, 4)");
                    table.CheckConstraint("ck_ai_recommendations_risk", "risk_level IN (1, 2, 3, 4)");
                    table.ForeignKey(
                        name: "FK_ai_recommendations_inspections_inspection_id",
                        column: x => x.inspection_id,
                        principalTable: "inspections",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ai_recommendations_users_generated_by",
                        column: x => x.generated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    technician_id = table.Column<Guid>(type: "uuid", nullable: true),
                    maintenance_schedule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ai_recommendation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false, defaultValue: 2),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    estimated_cost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    actual_cost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    scheduled_date = table.Column<DateOnly>(type: "date", nullable: true),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_orders", x => x.id);
                    table.CheckConstraint("ck_work_orders_actual_cost", "actual_cost IS NULL OR actual_cost >= 0");
                    table.CheckConstraint("ck_work_orders_assignment", "status NOT IN (2, 3, 4)\nOR technician_id IS NOT NULL");
                    table.CheckConstraint("ck_work_orders_completed", "status <> 4 OR\n(completed_at IS NOT NULL\n AND actual_cost IS NOT NULL)");
                    table.CheckConstraint("ck_work_orders_completion_date", "completed_at IS NULL OR\n(started_at IS NOT NULL AND\n completed_at >= started_at)");
                    table.CheckConstraint("ck_work_orders_estimated_cost", "estimated_cost IS NULL OR estimated_cost >= 0");
                    table.CheckConstraint("ck_work_orders_priority", "priority IN (1, 2, 3, 4)");
                    table.CheckConstraint("ck_work_orders_source", "maintenance_schedule_id IS NULL\nOR ai_recommendation_id IS NULL");
                    table.CheckConstraint("ck_work_orders_started", "status NOT IN (3, 4)\nOR started_at IS NOT NULL");
                    table.CheckConstraint("ck_work_orders_status", "status IN (1, 2, 3, 4, 5)");
                    table.CheckConstraint("ck_work_orders_type", "type IN (1, 2, 3)");
                    table.ForeignKey(
                        name: "FK_work_orders_ai_recommendations_ai_recommendation_id",
                        column: x => x.ai_recommendation_id,
                        principalTable: "ai_recommendations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_orders_equipment_equipment_id",
                        column: x => x.equipment_id,
                        principalTable: "equipment",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_orders_maintenance_schedules_maintenance_schedule_id",
                        column: x => x.maintenance_schedule_id,
                        principalTable: "maintenance_schedules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_orders_technicians_technician_id",
                        column: x => x.technician_id,
                        principalTable: "technicians",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_orders_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_orders_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_order_activities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    work_order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    previous_status = table.Column<int>(type: "integer", nullable: true),
                    new_status = table.Column<int>(type: "integer", nullable: false),
                    remarks = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_order_activities", x => x.id);
                    table.CheckConstraint("ck_activities_new_status", "new_status IN (1, 2, 3, 4, 5)");
                    table.CheckConstraint("ck_activities_previous_status", "previous_status IS NULL\nOR previous_status IN (1, 2, 3, 4, 5)");
                    table.ForeignKey(
                        name: "FK_work_order_activities_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_order_activities_work_orders_work_order_id",
                        column: x => x.work_order_id,
                        principalTable: "work_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "description", "name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "System administrator", "Admin" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "Maintenance supervisor", "Supervisor" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "Maintenance technician", "Technician" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ai_recommendations_generated_by",
                table: "ai_recommendations",
                column: "generated_by");

            migrationBuilder.CreateIndex(
                name: "IX_ai_recommendations_inspection_id",
                table: "ai_recommendations",
                column: "inspection_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_equipment_asset_code",
                table: "equipment",
                column: "asset_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_equipment_category_id_status",
                table: "equipment",
                columns: new[] { "category_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_equipment_created_by",
                table: "equipment",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_equipment_serial_number",
                table: "equipment",
                column: "serial_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_equipment_status",
                table: "equipment",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_equipment_updated_by",
                table: "equipment",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_equipment_categories_created_by",
                table: "equipment_categories",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_equipment_categories_name",
                table: "equipment_categories",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_equipment_categories_updated_by",
                table: "equipment_categories",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_equipment_specifications_equipment_id",
                table: "equipment_specifications",
                column: "equipment_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inspections_created_by",
                table: "inspections",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_inspections_equipment_id_inspection_date",
                table: "inspections",
                columns: new[] { "equipment_id", "inspection_date" });

            migrationBuilder.CreateIndex(
                name: "IX_inspections_technician_id",
                table: "inspections",
                column: "technician_id");

            migrationBuilder.CreateIndex(
                name: "IX_inspections_updated_by",
                table: "inspections",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_maintenance_schedules_created_by",
                table: "maintenance_schedules",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_maintenance_schedules_equipment_id",
                table: "maintenance_schedules",
                column: "equipment_id");

            migrationBuilder.CreateIndex(
                name: "IX_maintenance_schedules_is_active_next_maintenance_date",
                table: "maintenance_schedules",
                columns: new[] { "is_active", "next_maintenance_date" });

            migrationBuilder.CreateIndex(
                name: "IX_maintenance_schedules_updated_by",
                table: "maintenance_schedules",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_family_id",
                table: "refresh_tokens",
                column: "family_id");

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_replace_by_token_id",
                table: "refresh_tokens",
                column: "replace_by_token_id");

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_user_id_expires_at",
                table: "refresh_tokens",
                columns: new[] { "user_id", "expires_at" });

            migrationBuilder.CreateIndex(
                name: "IX_roles_name",
                table: "roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_technicians_created_by",
                table: "technicians",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_technicians_employee_code",
                table: "technicians",
                column: "employee_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_technicians_updated_by",
                table: "technicians",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_technicians_user_id",
                table: "technicians",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_role_id",
                table: "users",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_activities_created_by",
                table: "work_order_activities",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_activities_work_order_id_created_at",
                table: "work_order_activities",
                columns: new[] { "work_order_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_ai_recommendation_id",
                table: "work_orders",
                column: "ai_recommendation_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_completed_at",
                table: "work_orders",
                column: "completed_at");

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_created_by",
                table: "work_orders",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_equipment_id_status",
                table: "work_orders",
                columns: new[] { "equipment_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_maintenance_schedule_id",
                table: "work_orders",
                column: "maintenance_schedule_id",
                unique: true,
                filter: "maintenance_schedule_id IS NOT NULL\nAND status IN (1, 2, 3)");

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_scheduled_date",
                table: "work_orders",
                column: "scheduled_date");

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_status_priority",
                table: "work_orders",
                columns: new[] { "status", "priority" });

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_technician_id_status",
                table: "work_orders",
                columns: new[] { "technician_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_work_orders_updated_by",
                table: "work_orders",
                column: "updated_by");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "equipment_specifications");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "work_order_activities");

            migrationBuilder.DropTable(
                name: "work_orders");

            migrationBuilder.DropTable(
                name: "ai_recommendations");

            migrationBuilder.DropTable(
                name: "maintenance_schedules");

            migrationBuilder.DropTable(
                name: "inspections");

            migrationBuilder.DropTable(
                name: "equipment");

            migrationBuilder.DropTable(
                name: "technicians");

            migrationBuilder.DropTable(
                name: "equipment_categories");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "roles");
        }
    }
}
