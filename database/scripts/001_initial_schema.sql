CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
CREATE TABLE roles (
    id uuid NOT NULL,
    name character varying(50) NOT NULL,
    description character varying(250),
    CONSTRAINT "PK_roles" PRIMARY KEY (id)
);

CREATE TABLE users (
    id uuid NOT NULL,
    full_name character varying(150) NOT NULL,
    email character varying(254) NOT NULL,
    password_hash character varying(500) NOT NULL,
    role_id uuid NOT NULL,
    is_active boolean NOT NULL DEFAULT TRUE,
    created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    updated_at timestamp with time zone,
    CONSTRAINT "PK_users" PRIMARY KEY (id),
    CONSTRAINT ck_users_email_normalized CHECK (email = lower(btrim(email))),
    CONSTRAINT "FK_users_roles_role_id" FOREIGN KEY (role_id) REFERENCES roles (id) ON DELETE RESTRICT
);

CREATE TABLE equipment_categories (
    id uuid NOT NULL,
    name character varying(100) NOT NULL,
    description character varying(500),
    is_active boolean NOT NULL DEFAULT TRUE,
    created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    created_by uuid NOT NULL,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_equipment_categories" PRIMARY KEY (id),
    CONSTRAINT "FK_equipment_categories_users_created_by" FOREIGN KEY (created_by) REFERENCES users (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_equipment_categories_users_updated_by" FOREIGN KEY (updated_by) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE refresh_tokens (
    id uuid NOT NULL,
    user_id uuid NOT NULL,
    token_hash character varying(64) NOT NULL,
    family_id uuid NOT NULL,
    created_at timestamp with time zone NOT NULL,
    expires_at timestamp with time zone NOT NULL,
    revoked_at timestamp with time zone,
    replace_by_token_id uuid,
    CONSTRAINT "PK_refresh_tokens" PRIMARY KEY (id),
    CONSTRAINT ck_refresh_tokens_expiration CHECK (expires_at > created_at),
    CONSTRAINT ck_refresh_tokens_revocation CHECK (revoked_at IS NULL OR revoked_at >= created_at),
    CONSTRAINT "FK_refresh_tokens_refresh_tokens_replace_by_token_id" FOREIGN KEY (replace_by_token_id) REFERENCES refresh_tokens (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_refresh_tokens_users_user_id" FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE technicians (
    id uuid NOT NULL,
    user_id uuid NOT NULL,
    employee_code character varying(50) NOT NULL,
    specialization character varying(150) NOT NULL,
    phone_number character varying(30),
    is_active boolean NOT NULL DEFAULT TRUE,
    created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    created_by uuid NOT NULL,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_technicians" PRIMARY KEY (id),
    CONSTRAINT "FK_technicians_users_created_by" FOREIGN KEY (created_by) REFERENCES users (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_technicians_users_updated_by" FOREIGN KEY (updated_by) REFERENCES users (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_technicians_users_user_id" FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE equipment (
    id uuid NOT NULL,
    category_id uuid NOT NULL,
    asset_code character varying(50) NOT NULL,
    name character varying(150) NOT NULL,
    serial_number character varying(100) NOT NULL,
    manufacturer character varying(100) NOT NULL,
    model character varying(100) NOT NULL,
    status integer NOT NULL DEFAULT 1,
    purchase_date date,
    purchase_cost numeric(12,2),
    operating_hours numeric(12,2) NOT NULL,
    created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    created_by uuid NOT NULL,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_equipment" PRIMARY KEY (id),
    CONSTRAINT ck_equipment_operating_hours CHECK (operating_hours >= 0),
    CONSTRAINT ck_equipment_purchase_cost CHECK (purchase_cost IS NULL OR purchase_cost >= 0),
    CONSTRAINT ck_equipment_status CHECK (status IN (1, 2, 3, 4)),
    CONSTRAINT "FK_equipment_equipment_categories_category_id" FOREIGN KEY (category_id) REFERENCES equipment_categories (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_equipment_users_created_by" FOREIGN KEY (created_by) REFERENCES users (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_equipment_users_updated_by" FOREIGN KEY (updated_by) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE equipment_specifications (
    id uuid NOT NULL,
    equipment_id uuid NOT NULL,
    engine_type character varying(100),
    power_rating numeric(12,2),
    fuel_type integer,
    weight numeric(12,2),
    max_operating_temperature numeric(7,2),
    additional_notes character varying(2000),
    CONSTRAINT "PK_equipment_specifications" PRIMARY KEY (id),
    CONSTRAINT ck_specifications_fuel_type CHECK (fuel_type IS NULL OR fuel_type IN (1, 2, 3, 4, 5)),
    CONSTRAINT ck_specifications_power CHECK (power_rating IS NULL OR power_rating > 0),
    CONSTRAINT ck_specifications_weight CHECK (weight IS NULL OR weight > 0),
    CONSTRAINT "FK_equipment_specifications_equipment_equipment_id" FOREIGN KEY (equipment_id) REFERENCES equipment (id) ON DELETE RESTRICT
);

CREATE TABLE inspections (
    id uuid NOT NULL,
    equipment_id uuid NOT NULL,
    technician_id uuid NOT NULL,
    inspection_date timestamp with time zone NOT NULL,
    operating_hours numeric(12,2) NOT NULL,
    temperature numeric(7,2),
    vibration_level numeric(10,3),
    condition integer NOT NULL,
    findings character varying(4000) NOT NULL,
    created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    created_by uuid NOT NULL,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_inspections" PRIMARY KEY (id),
    CONSTRAINT ck_inspections_condition CHECK (condition IN (1, 2, 3, 4)),
    CONSTRAINT ck_inspections_operating_hours CHECK (operating_hours >= 0),
    CONSTRAINT ck_inspections_vibration CHECK (vibration_level IS NULL OR vibration_level >= 0),
    CONSTRAINT "FK_inspections_equipment_equipment_id" FOREIGN KEY (equipment_id) REFERENCES equipment (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_inspections_technicians_technician_id" FOREIGN KEY (technician_id) REFERENCES technicians (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_inspections_users_created_by" FOREIGN KEY (created_by) REFERENCES users (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_inspections_users_updated_by" FOREIGN KEY (updated_by) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE maintenance_schedules (
    id uuid NOT NULL,
    equipment_id uuid NOT NULL,
    title character varying(200) NOT NULL,
    description character varying(2000),
    interval_days integer NOT NULL,
    last_maintenance_date date,
    next_maintenance_date date NOT NULL,
    is_active boolean NOT NULL DEFAULT TRUE,
    created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    created_by uuid NOT NULL,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_maintenance_schedules" PRIMARY KEY (id),
    CONSTRAINT ck_schedules_dates CHECK (last_maintenance_date IS NULL
OR next_maintenance_date > last_maintenance_date),
    CONSTRAINT ck_schedules_interval CHECK (interval_days > 0),
    CONSTRAINT "FK_maintenance_schedules_equipment_equipment_id" FOREIGN KEY (equipment_id) REFERENCES equipment (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_maintenance_schedules_users_created_by" FOREIGN KEY (created_by) REFERENCES users (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_maintenance_schedules_users_updated_by" FOREIGN KEY (updated_by) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE ai_recommendations (
    id uuid NOT NULL,
    inspection_id uuid NOT NULL,
    risk_level integer NOT NULL,
    summary character varying(4000) NOT NULL,
    possible_causes text[] NOT NULL,
    recommended_actions text[] NOT NULL,
    suggested_priority integer NOT NULL,
    model_name character varying(100) NOT NULL,
    generated_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    generated_by uuid NOT NULL,
    CONSTRAINT "PK_ai_recommendations" PRIMARY KEY (id),
    CONSTRAINT ck_ai_recommendations_priority CHECK (suggested_priority IN (1, 2, 3, 4)),
    CONSTRAINT ck_ai_recommendations_risk CHECK (risk_level IN (1, 2, 3, 4)),
    CONSTRAINT "FK_ai_recommendations_inspections_inspection_id" FOREIGN KEY (inspection_id) REFERENCES inspections (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_ai_recommendations_users_generated_by" FOREIGN KEY (generated_by) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE work_orders (
    id uuid NOT NULL,
    equipment_id uuid NOT NULL,
    technician_id uuid,
    maintenance_schedule_id uuid,
    ai_recommendation_id uuid,
    title character varying(200) NOT NULL,
    description character varying(4000) NOT NULL,
    type integer NOT NULL,
    priority integer NOT NULL DEFAULT 2,
    status integer NOT NULL DEFAULT 1,
    estimated_cost numeric(12,2),
    actual_cost numeric(12,2),
    scheduled_date date,
    started_at timestamp with time zone,
    completed_at timestamp with time zone,
    created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    created_by uuid NOT NULL,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_work_orders" PRIMARY KEY (id),
    CONSTRAINT ck_work_orders_actual_cost CHECK (actual_cost IS NULL OR actual_cost >= 0),
    CONSTRAINT ck_work_orders_assignment CHECK (status NOT IN (2, 3, 4)
OR technician_id IS NOT NULL),
    CONSTRAINT ck_work_orders_completed CHECK (status <> 4 OR
(completed_at IS NOT NULL
 AND actual_cost IS NOT NULL)),
    CONSTRAINT ck_work_orders_completion_date CHECK (completed_at IS NULL OR
(started_at IS NOT NULL AND
 completed_at >= started_at)),
    CONSTRAINT ck_work_orders_estimated_cost CHECK (estimated_cost IS NULL OR estimated_cost >= 0),
    CONSTRAINT ck_work_orders_priority CHECK (priority IN (1, 2, 3, 4)),
    CONSTRAINT ck_work_orders_source CHECK (maintenance_schedule_id IS NULL
OR ai_recommendation_id IS NULL),
    CONSTRAINT ck_work_orders_started CHECK (status NOT IN (3, 4)
OR started_at IS NOT NULL),
    CONSTRAINT ck_work_orders_status CHECK (status IN (1, 2, 3, 4, 5)),
    CONSTRAINT ck_work_orders_type CHECK (type IN (1, 2, 3)),
    CONSTRAINT "FK_work_orders_ai_recommendations_ai_recommendation_id" FOREIGN KEY (ai_recommendation_id) REFERENCES ai_recommendations (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_work_orders_equipment_equipment_id" FOREIGN KEY (equipment_id) REFERENCES equipment (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_work_orders_maintenance_schedules_maintenance_schedule_id" FOREIGN KEY (maintenance_schedule_id) REFERENCES maintenance_schedules (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_work_orders_technicians_technician_id" FOREIGN KEY (technician_id) REFERENCES technicians (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_work_orders_users_created_by" FOREIGN KEY (created_by) REFERENCES users (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_work_orders_users_updated_by" FOREIGN KEY (updated_by) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE work_order_activities (
    id uuid NOT NULL,
    work_order_id uuid NOT NULL,
    previous_status integer,
    new_status integer NOT NULL,
    remarks character varying(2000),
    created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
    created_by uuid NOT NULL,
    CONSTRAINT "PK_work_order_activities" PRIMARY KEY (id),
    CONSTRAINT ck_activities_new_status CHECK (new_status IN (1, 2, 3, 4, 5)),
    CONSTRAINT ck_activities_previous_status CHECK (previous_status IS NULL
OR previous_status IN (1, 2, 3, 4, 5)),
    CONSTRAINT "FK_work_order_activities_users_created_by" FOREIGN KEY (created_by) REFERENCES users (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_work_order_activities_work_orders_work_order_id" FOREIGN KEY (work_order_id) REFERENCES work_orders (id) ON DELETE RESTRICT
);

INSERT INTO roles (id, description, name)
VALUES ('00000000-0000-0000-0000-000000000001', 'System administrator', 'Admin');
INSERT INTO roles (id, description, name)
VALUES ('00000000-0000-0000-0000-000000000002', 'Maintenance supervisor', 'Supervisor');
INSERT INTO roles (id, description, name)
VALUES ('00000000-0000-0000-0000-000000000003', 'Maintenance technician', 'Technician');

CREATE INDEX "IX_ai_recommendations_generated_by" ON ai_recommendations (generated_by);

CREATE UNIQUE INDEX "IX_ai_recommendations_inspection_id" ON ai_recommendations (inspection_id);

CREATE UNIQUE INDEX "IX_equipment_asset_code" ON equipment (asset_code);

CREATE INDEX "IX_equipment_category_id_status" ON equipment (category_id, status);

CREATE INDEX "IX_equipment_created_by" ON equipment (created_by);

CREATE UNIQUE INDEX "IX_equipment_serial_number" ON equipment (serial_number);

CREATE INDEX "IX_equipment_status" ON equipment (status);

CREATE INDEX "IX_equipment_updated_by" ON equipment (updated_by);

CREATE INDEX "IX_equipment_categories_created_by" ON equipment_categories (created_by);

CREATE UNIQUE INDEX "IX_equipment_categories_name" ON equipment_categories (name);

CREATE INDEX "IX_equipment_categories_updated_by" ON equipment_categories (updated_by);

CREATE UNIQUE INDEX "IX_equipment_specifications_equipment_id" ON equipment_specifications (equipment_id);

CREATE INDEX "IX_inspections_created_by" ON inspections (created_by);

CREATE INDEX "IX_inspections_equipment_id_inspection_date" ON inspections (equipment_id, inspection_date);

CREATE INDEX "IX_inspections_technician_id" ON inspections (technician_id);

CREATE INDEX "IX_inspections_updated_by" ON inspections (updated_by);

CREATE INDEX "IX_maintenance_schedules_created_by" ON maintenance_schedules (created_by);

CREATE INDEX "IX_maintenance_schedules_equipment_id" ON maintenance_schedules (equipment_id);

CREATE INDEX "IX_maintenance_schedules_is_active_next_maintenance_date" ON maintenance_schedules (is_active, next_maintenance_date);

CREATE INDEX "IX_maintenance_schedules_updated_by" ON maintenance_schedules (updated_by);

CREATE INDEX "IX_refresh_tokens_family_id" ON refresh_tokens (family_id);

CREATE INDEX "IX_refresh_tokens_replace_by_token_id" ON refresh_tokens (replace_by_token_id);

CREATE UNIQUE INDEX "IX_refresh_tokens_token_hash" ON refresh_tokens (token_hash);

CREATE INDEX "IX_refresh_tokens_user_id_expires_at" ON refresh_tokens (user_id, expires_at);

CREATE UNIQUE INDEX "IX_roles_name" ON roles (name);

CREATE INDEX "IX_technicians_created_by" ON technicians (created_by);

CREATE UNIQUE INDEX "IX_technicians_employee_code" ON technicians (employee_code);

CREATE INDEX "IX_technicians_updated_by" ON technicians (updated_by);

CREATE UNIQUE INDEX "IX_technicians_user_id" ON technicians (user_id);

CREATE UNIQUE INDEX "IX_users_email" ON users (email);

CREATE INDEX "IX_users_role_id" ON users (role_id);

CREATE INDEX "IX_work_order_activities_created_by" ON work_order_activities (created_by);

CREATE INDEX "IX_work_order_activities_work_order_id_created_at" ON work_order_activities (work_order_id, created_at);

CREATE UNIQUE INDEX "IX_work_orders_ai_recommendation_id" ON work_orders (ai_recommendation_id);

CREATE INDEX "IX_work_orders_completed_at" ON work_orders (completed_at);

CREATE INDEX "IX_work_orders_created_by" ON work_orders (created_by);

CREATE INDEX "IX_work_orders_equipment_id_status" ON work_orders (equipment_id, status);

CREATE UNIQUE INDEX "IX_work_orders_maintenance_schedule_id" ON work_orders (maintenance_schedule_id) WHERE maintenance_schedule_id IS NOT NULL
AND status IN (1, 2, 3);

CREATE INDEX "IX_work_orders_scheduled_date" ON work_orders (scheduled_date);

CREATE INDEX "IX_work_orders_status_priority" ON work_orders (status, priority);

CREATE INDEX "IX_work_orders_technician_id_status" ON work_orders (technician_id, status);

CREATE INDEX "IX_work_orders_updated_by" ON work_orders (updated_by);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261220033503_InitialCreate', '10.0.16');

COMMIT;

