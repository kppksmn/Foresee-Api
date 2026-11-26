using System.Data;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using Infrastructure.Repositories;

namespace Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IDbConnection db)
    {
        var sql = @"
            CREATE TABLE IF NOT EXISTS users (
                id BIGSERIAL PRIMARY KEY,
                username VARCHAR(100) NOT NULL,
                password_hash VARCHAR(255) NOT NULL,
                role VARCHAR(50) NOT NULL,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                last_login_at TIMESTAMPTZ NULL,
                active_token_id VARCHAR(255) NULL,
                created_by BIGINT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_by BIGINT NULL,
                updated_at TIMESTAMPTZ NULL,
                deleted_by BIGINT NULL,
                deleted_at TIMESTAMPTZ NULL
            );

            ALTER TABLE users ADD COLUMN IF NOT EXISTS active_token_id VARCHAR(255) NULL;
            ALTER TABLE users ADD COLUMN IF NOT EXISTS active_web_token_id VARCHAR(255) NULL;
            ALTER TABLE users ADD COLUMN IF NOT EXISTS active_mobile_token_id VARCHAR(255) NULL;

            CREATE TABLE IF NOT EXISTS vehicle_types (
                id BIGSERIAL PRIMARY KEY,
                name VARCHAR(100) NOT NULL UNIQUE,
                created_by BIGINT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_by BIGINT NULL,
                updated_at TIMESTAMPTZ NULL,
                deleted_by BIGINT NULL,
                deleted_at TIMESTAMPTZ NULL
            );

            ALTER TABLE vehicle_types DROP COLUMN IF EXISTS description;
            ALTER TABLE vehicle_types ADD COLUMN IF NOT EXISTS created_by BIGINT NULL;
            ALTER TABLE vehicle_types ADD COLUMN IF NOT EXISTS updated_by BIGINT NULL;
            ALTER TABLE vehicle_types ADD COLUMN IF NOT EXISTS updated_at TIMESTAMPTZ NULL;
            ALTER TABLE vehicle_types ADD COLUMN IF NOT EXISTS deleted_by BIGINT NULL;
            ALTER TABLE vehicle_types ADD COLUMN IF NOT EXISTS deleted_at TIMESTAMPTZ NULL;

            CREATE TABLE IF NOT EXISTS vehicles (
                id BIGSERIAL PRIMARY KEY,
                vehicle_number VARCHAR(50) NULL,
                plate_number VARCHAR(50) NOT NULL UNIQUE,
                vehicle_type_id BIGINT NULL REFERENCES vehicle_types(id) ON DELETE SET NULL,
                wor8_expiration_date DATE NULL,
                ref_vehicle_id BIGINT NULL REFERENCES vehicles(id) ON DELETE SET NULL,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_by BIGINT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_by BIGINT NULL,
                updated_at TIMESTAMPTZ NULL,
                deleted_by BIGINT NULL,
                deleted_at TIMESTAMPTZ NULL
            );

            CREATE TABLE IF NOT EXISTS user_profiles (
                id BIGSERIAL PRIMARY KEY,
                user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
                employee_code VARCHAR(50) NOT NULL,
                title_prefix VARCHAR(50) NULL,
                first_name VARCHAR(100) NOT NULL,
                last_name VARCHAR(100) NOT NULL,
                id_card_no VARCHAR(20) NULL,
                phone VARCHAR(20) NOT NULL,
                email VARCHAR(255) NULL,
                birth_date DATE NULL,
                license_no VARCHAR(100) NULL,
                license_issue_date DATE NULL,
                license_expiration_date DATE NULL,
                vehicle_id BIGINT NULL REFERENCES vehicles(id) ON DELETE SET NULL,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_by BIGINT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_by BIGINT NULL,
                updated_at TIMESTAMPTZ NULL,
                deleted_by BIGINT NULL,
                deleted_at TIMESTAMPTZ NULL
            );

            -- Add birth_date, id_card_no, title_prefix, and supplier workplace columns if missing on existing user_profiles
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS title_prefix VARCHAR(50) NULL;
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS birth_date DATE NULL;
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS id_card_no VARCHAR(20) NULL;
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS company_name VARCHAR(255) NULL;
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS workplace_address TEXT NULL;
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS map_location_name TEXT NULL;
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS workplace_lat DOUBLE PRECISION NULL;
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS workplace_lng DOUBLE PRECISION NULL;
            ALTER TABLE user_profiles ADD COLUMN IF NOT EXISTS adr_expiration_date DATE NULL;

            -- Drop old foreign key constraints on existing tables that referenced drivers table
            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'jobs') THEN
                    ALTER TABLE jobs DROP CONSTRAINT IF EXISTS jobs_driver_id_fkey;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'job_assignment_histories') THEN
                    ALTER TABLE job_assignment_histories DROP CONSTRAINT IF EXISTS job_assignment_histories_driver_id_fkey;
                END IF;
            END $$;

            -- Always drop drivers table explicitly
            DROP TABLE IF EXISTS drivers CASCADE;

            -- Remove old unique constraints if exist
            ALTER TABLE users DROP CONSTRAINT IF EXISTS users_username_key;

            -- Partial Unique Indexes
            CREATE UNIQUE INDEX IF NOT EXISTS uq_users_username_active ON users(username) WHERE deleted_at IS NULL;
            CREATE UNIQUE INDEX IF NOT EXISTS uq_user_profiles_employee_code_active ON user_profiles(employee_code) WHERE deleted_at IS NULL;
            CREATE UNIQUE INDEX IF NOT EXISTS uq_user_profiles_id_card_no_active ON user_profiles(id_card_no) WHERE deleted_at IS NULL AND id_card_no IS NOT NULL AND id_card_no != '';

            -- Update vehicle columns for vehicle_number, wor8_expiration_date, and ref_vehicle_id
            DROP INDEX IF EXISTS uq_vehicles_vehicle_number;
            ALTER TABLE vehicles ADD COLUMN IF NOT EXISTS vehicle_number VARCHAR(50) NULL;
            ALTER TABLE vehicles ADD COLUMN IF NOT EXISTS wor8_expiration_date DATE NULL;
            ALTER TABLE vehicles ADD COLUMN IF NOT EXISTS ref_vehicle_id BIGINT NULL REFERENCES vehicles(id) ON DELETE SET NULL;
            ALTER TABLE vehicles DROP COLUMN IF EXISTS head_plate_number;
            ALTER TABLE vehicles DROP COLUMN IF EXISTS tail_plate_number;
            ALTER TABLE vehicles DROP COLUMN IF EXISTS province;
            ALTER TABLE vehicles DROP COLUMN IF EXISTS model;
            ALTER TABLE vehicles DROP COLUMN IF EXISTS capacity;
            CREATE INDEX IF NOT EXISTS idx_vehicles_vehicle_number ON vehicles(vehicle_number);
            CREATE INDEX IF NOT EXISTS idx_vehicles_ref_vehicle_id ON vehicles(ref_vehicle_id);

            CREATE TABLE IF NOT EXISTS refresh_tokens (
                id BIGSERIAL PRIMARY KEY,
                user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
                token_hash VARCHAR(255) NOT NULL UNIQUE,
                channel INT NOT NULL DEFAULT 1,
                expires_at TIMESTAMPTZ NOT NULL,
                revoked_at TIMESTAMPTZ NULL,
                replaced_by_token_id BIGINT NULL REFERENCES refresh_tokens(id),
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
            );

            ALTER TABLE refresh_tokens ADD COLUMN IF NOT EXISTS channel INT NOT NULL DEFAULT 1;

            -- Table: user_workplaces (for Supplier multiple workplaces / locations)
            CREATE TABLE IF NOT EXISTS user_workplaces (
                id BIGSERIAL PRIMARY KEY,
                user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
                location_name VARCHAR(200) NOT NULL,
                contact_name VARCHAR(100) NULL,
                contact_phone VARCHAR(50) NULL,
                workplace_address TEXT NULL,
                map_location_name TEXT NULL,
                workplace_lat DOUBLE PRECISION NULL,
                workplace_lng DOUBLE PRECISION NULL,
                is_primary BOOLEAN NOT NULL DEFAULT FALSE,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMPTZ NULL
            );
            ALTER TABLE user_workplaces ADD COLUMN IF NOT EXISTS map_location_name TEXT NULL;
            CREATE INDEX IF NOT EXISTS idx_user_workplaces_user_id ON user_workplaces(user_id);

            -- Migrate legacy 'Staff Admin' role to 'Supervisor'
            UPDATE users SET role = 'Supervisor' WHERE role = 'Staff Admin';

            CREATE TABLE IF NOT EXISTS jobs (
                id BIGSERIAL PRIMARY KEY,
                job_number VARCHAR(50) NOT NULL UNIQUE,
                title VARCHAR(200) NOT NULL,
                description TEXT NULL,
                driver_id BIGINT NULL REFERENCES user_profiles(id) ON DELETE SET NULL,
                vehicle_id BIGINT NULL REFERENCES vehicles(id) ON DELETE SET NULL,
                tail_vehicle_id BIGINT NULL REFERENCES vehicles(id) ON DELETE SET NULL,
                status VARCHAR(50) NOT NULL DEFAULT 'Pending',
                pickup_location TEXT NOT NULL,
                pickup_lat DOUBLE PRECISION NULL,
                pickup_lng DOUBLE PRECISION NULL,
                scheduled_start_at TIMESTAMPTZ NULL,
                started_at TIMESTAMPTZ NULL,
                arrived_at TIMESTAMPTZ NULL,
                completed_at TIMESTAMPTZ NULL,
                cancelled_at TIMESTAMPTZ NULL,
                cancellation_reason TEXT NULL,
                row_version INT NOT NULL DEFAULT 1,
                created_by BIGINT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMPTZ NULL,
                deleted_by BIGINT NULL,
                deleted_at TIMESTAMPTZ NULL
            );

            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS tail_vehicle_id BIGINT NULL REFERENCES vehicles(id) ON DELETE SET NULL;
            CREATE INDEX IF NOT EXISTS idx_jobs_tail_vehicle_id ON jobs(tail_vehicle_id);
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS pickup_lat DOUBLE PRECISION NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS pickup_lng DOUBLE PRECISION NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS contact_name VARCHAR(200) NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS contact_phone VARCHAR(50) NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS companions TEXT NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS companion_id BIGINT NULL REFERENCES users(id) ON DELETE SET NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS updated_by BIGINT NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS cancelled_by BIGINT NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS supplier_id BIGINT NULL REFERENCES users(id) ON DELETE SET NULL;
            ALTER TABLE jobs ADD COLUMN IF NOT EXISTS company_name VARCHAR(255) NULL;
            CREATE INDEX IF NOT EXISTS idx_jobs_companion_id ON jobs(companion_id);
            CREATE INDEX IF NOT EXISTS idx_jobs_supplier_id ON jobs(supplier_id);
            ALTER TABLE jobs DROP COLUMN IF EXISTS dropoff_location;

            CREATE TABLE IF NOT EXISTS job_status_histories (
                id BIGSERIAL PRIMARY KEY,
                job_id BIGINT NOT NULL REFERENCES jobs(id) ON DELETE CASCADE,
                from_status VARCHAR(50) NULL,
                to_status VARCHAR(50) NOT NULL,
                changed_by BIGINT NOT NULL REFERENCES users(id),
                notes TEXT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
            );

            CREATE TABLE IF NOT EXISTS job_assignment_histories (
                id BIGSERIAL PRIMARY KEY,
                job_id BIGINT NOT NULL REFERENCES jobs(id) ON DELETE CASCADE,
                driver_id BIGINT NOT NULL REFERENCES user_profiles(id),
                assigned_by BIGINT NOT NULL REFERENCES users(id),
                assigned_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                unassigned_at TIMESTAMPTZ NULL
            );

            -- Always execute DROP TABLE IF EXISTS drivers CASCADE to remove drivers table if present
            DROP TABLE IF EXISTS drivers CASCADE;

            CREATE TABLE IF NOT EXISTS notification_outbox (
                id BIGSERIAL PRIMARY KEY,
                user_id BIGINT NOT NULL REFERENCES users(id),
                title VARCHAR(200) NOT NULL,
                body TEXT NOT NULL,
                payload_json TEXT NULL,
                is_processed BOOLEAN NOT NULL DEFAULT FALSE,
                processed_at TIMESTAMPTZ NULL,
                is_read BOOLEAN NOT NULL DEFAULT FALSE,
                read_at TIMESTAMPTZ NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
            );

            ALTER TABLE notification_outbox ADD COLUMN IF NOT EXISTS is_read BOOLEAN NOT NULL DEFAULT FALSE;
            ALTER TABLE notification_outbox ADD COLUMN IF NOT EXISTS read_at TIMESTAMPTZ NULL;

            CREATE TABLE IF NOT EXISTS audit_logs (
                id BIGSERIAL PRIMARY KEY,
                user_id BIGINT NULL,
                action VARCHAR(100) NOT NULL,
                entity_name VARCHAR(100) NOT NULL,
                entity_id VARCHAR(100) NULL,
                details TEXT NULL,
                details_json TEXT NULL,
                ip_address VARCHAR(50) NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
            );

            ALTER TABLE audit_logs ADD COLUMN IF NOT EXISTS details TEXT NULL;

            CREATE TABLE IF NOT EXISTS user_devices (
                id BIGSERIAL PRIMARY KEY,
                user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
                device_id VARCHAR(255) NOT NULL,
                device_name VARCHAR(255) NULL,
                device_model VARCHAR(255) NULL,
                app_version VARCHAR(50) NULL,
                fcm_token TEXT NULL,
                ip_address VARCHAR(50) NULL,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMPTZ NULL,
                deleted_at TIMESTAMPTZ NULL
            );

            CREATE TABLE IF NOT EXISTS menus (
                id BIGSERIAL PRIMARY KEY,
                name_th VARCHAR(255) NOT NULL,
                name_en VARCHAR(255) NOT NULL,
                endpoint VARCHAR(255) NULL,
                menu_type INT NOT NULL DEFAULT 1,
                external_url TEXT NULL,
                target_path VARCHAR(255) NULL,
                open_mode INT NOT NULL DEFAULT 1,
                authentication_mode INT NOT NULL DEFAULT 1,
                parent_id BIGINT NULL REFERENCES menus(id) ON DELETE CASCADE,
                seq INT NOT NULL DEFAULT 1,
                is_public BOOLEAN NOT NULL DEFAULT FALSE,
                is_driver BOOLEAN NOT NULL DEFAULT FALSE,
                is_supplier BOOLEAN NOT NULL DEFAULT FALSE,
                is_marketing BOOLEAN NOT NULL DEFAULT FALSE,
                is_read BOOLEAN NOT NULL DEFAULT FALSE,
                is_create BOOLEAN NOT NULL DEFAULT FALSE,
                is_update BOOLEAN NOT NULL DEFAULT FALSE,
                is_delete BOOLEAN NOT NULL DEFAULT FALSE,
                is_import BOOLEAN NOT NULL DEFAULT FALSE,
                is_export BOOLEAN NOT NULL DEFAULT FALSE,
                created_by BIGINT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_by BIGINT NULL,
                updated_at TIMESTAMPTZ NULL,
                deleted_by BIGINT NULL,
                deleted_at TIMESTAMPTZ NULL
            );

            ALTER TABLE menus ADD COLUMN IF NOT EXISTS is_driver BOOLEAN NOT NULL DEFAULT FALSE;
            ALTER TABLE menus ADD COLUMN IF NOT EXISTS is_supplier BOOLEAN NOT NULL DEFAULT FALSE;

            CREATE TABLE IF NOT EXISTS user_menu_permissions (
                id BIGSERIAL PRIMARY KEY,
                user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
                menu_id BIGINT NOT NULL REFERENCES menus(id) ON DELETE CASCADE,
                is_read BOOLEAN NOT NULL DEFAULT FALSE,
                is_create BOOLEAN NOT NULL DEFAULT FALSE,
                is_update BOOLEAN NOT NULL DEFAULT FALSE,
                is_delete BOOLEAN NOT NULL DEFAULT FALSE,
                is_import BOOLEAN NOT NULL DEFAULT FALSE,
                is_export BOOLEAN NOT NULL DEFAULT FALSE,
                created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMPTZ NULL,
                CONSTRAINT uq_user_menu UNIQUE (user_id, menu_id)
            );

            CREATE INDEX IF NOT EXISTS idx_users_username ON users(username);
            CREATE INDEX IF NOT EXISTS idx_user_profiles_user_id ON user_profiles(user_id);
            CREATE INDEX IF NOT EXISTS idx_user_profiles_employee_code ON user_profiles(employee_code);
            CREATE INDEX IF NOT EXISTS idx_refresh_tokens_user_id ON refresh_tokens(user_id);
            CREATE INDEX IF NOT EXISTS idx_user_devices_user_id ON user_devices(user_id);
            CREATE INDEX IF NOT EXISTS idx_user_devices_device_id ON user_devices(device_id);
            CREATE INDEX IF NOT EXISTS idx_user_devices_fcm_token ON user_devices(fcm_token);
            CREATE INDEX IF NOT EXISTS idx_user_menu_permissions_user_id ON user_menu_permissions(user_id);
            CREATE INDEX IF NOT EXISTS idx_jobs_driver_id ON jobs(driver_id);
            CREATE INDEX IF NOT EXISTS idx_jobs_status ON jobs(status);
            CREATE INDEX IF NOT EXISTS idx_jobs_created_at ON jobs(created_at);
            CREATE INDEX IF NOT EXISTS idx_job_status_histories_job_id ON job_status_histories(job_id);
            CREATE INDEX IF NOT EXISTS idx_job_assignment_histories_job_id ON job_assignment_histories(job_id);
        ";

        await db.ExecuteAsync(sql);
        await db.ExecuteAsync("UPDATE menus SET name_th = 'จัดการงาน' WHERE endpoint = '/jobs' AND name_th = 'งานปัจจุบัน';");

        var passwordHash = PasswordHasher.HashPassword("admin123");
        var adminExists = await db.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM users WHERE username = 'admin';");
        if (adminExists == 0)
        {
            var insertAdminSql = @"
                INSERT INTO users (username, password_hash, role, is_active, created_at)
                VALUES ('admin', @passwordHash, 'Admin', TRUE, CURRENT_TIMESTAMP);";

            await db.ExecuteAsync(insertAdminSql, new { passwordHash });
        }

        var seedAdminProfileSql = @"
            INSERT INTO user_profiles (user_id, employee_code, first_name, last_name, phone, email, id_card_no, birth_date, is_active, created_at)
            SELECT id, 'ADM-001', 'ผู้ดูแลระบบ', 'ส่วนกลาง', '0800000000', 'admin@foresee.com', '1000000000001', '1990-01-01', TRUE, CURRENT_TIMESTAMP
            FROM users
            WHERE username = 'admin'
              AND NOT EXISTS (SELECT 1 FROM user_profiles WHERE user_id = users.id);";
        await db.ExecuteAsync(seedAdminProfileSql);

        var seedTypesSql = @"
            INSERT INTO vehicle_types (name) VALUES
            ('Roll Off เดี่ยว'),
            ('Tank เดี่ยว'),
            ('Roll Off 4 ล้อ'),
            ('Roll Off 6 ล้อ'),
            ('Lugger เดี่ยว'),
            ('Roll Off Hiab เดี่ยว'),
            ('Tenwhell Head เดี่ยว'),
            ('Super Vacuum'),
            ('Roll Off พ่วง'),
            ('Tank พ่วง'),
            ('Lugger พ่วง')
            ON CONFLICT (name) DO NOTHING;
        ";
        await db.ExecuteAsync(seedTypesSql);

        // Seed default full permissions for Admin users
        var seedAdminMenuPermsSql = @"
            -- Update existing names if needed
            UPDATE menus SET name_th = 'งานของฉัน (Driver)', name_en = 'My Jobs (Driver)', seq = 1 WHERE endpoint = '/driver/jobs';
            UPDATE menus SET name_th = 'งานของฉัน (Supplier)', name_en = 'My Jobs (Supplier)', seq = 1 WHERE endpoint = '/supplier/jobs';
            UPDATE menus SET name_th = 'ประวัติงานของฉัน (Driver)', name_en = 'My Job History (Driver)', seq = 2 WHERE endpoint = '/driver/jobs/history';
            UPDATE menus SET deleted_at = CURRENT_TIMESTAMP WHERE endpoint = '/supplier/jobs/history' AND deleted_at IS NULL;

            -- Ensure My Jobs for Driver
            INSERT INTO menus (name_th, name_en, endpoint, menu_type, open_mode, authentication_mode, parent_id, seq, is_public, is_driver, is_supplier, is_marketing, is_read, is_create, is_update, is_delete, is_import, is_export, created_at)
            SELECT 'งานของฉัน (Driver)', 'My Jobs (Driver)', '/driver/jobs', 1, 1, 1, NULL, 1, FALSE, TRUE, FALSE, FALSE, TRUE, FALSE, TRUE, FALSE, FALSE, FALSE, CURRENT_TIMESTAMP
            WHERE NOT EXISTS (SELECT 1 FROM menus WHERE endpoint = '/driver/jobs' AND deleted_at IS NULL);

            -- Ensure My Jobs History for Driver
            INSERT INTO menus (name_th, name_en, endpoint, menu_type, open_mode, authentication_mode, parent_id, seq, is_public, is_driver, is_supplier, is_marketing, is_read, is_create, is_update, is_delete, is_import, is_export, created_at)
            SELECT 'ประวัติงานของฉัน (Driver)', 'My Job History (Driver)', '/driver/jobs/history', 1, 1, 1, NULL, 2, FALSE, TRUE, FALSE, FALSE, TRUE, FALSE, FALSE, FALSE, FALSE, FALSE, CURRENT_TIMESTAMP
            WHERE NOT EXISTS (SELECT 1 FROM menus WHERE endpoint = '/driver/jobs/history' AND deleted_at IS NULL);

            -- Ensure My Jobs for Supplier
            INSERT INTO menus (name_th, name_en, endpoint, menu_type, open_mode, authentication_mode, parent_id, seq, is_public, is_driver, is_supplier, is_marketing, is_read, is_create, is_update, is_delete, is_import, is_export, created_at)
            SELECT 'งานของฉัน (Supplier)', 'My Jobs (Supplier)', '/supplier/jobs', 1, 1, 1, NULL, 1, FALSE, FALSE, TRUE, FALSE, TRUE, TRUE, TRUE, FALSE, FALSE, FALSE, CURRENT_TIMESTAMP
            WHERE NOT EXISTS (SELECT 1 FROM menus WHERE endpoint = '/supplier/jobs' AND deleted_at IS NULL);

            -- Ensure All Jobs under parent 'รายการงาน'
            INSERT INTO menus (name_th, name_en, endpoint, menu_type, open_mode, authentication_mode, parent_id, seq, is_public, is_driver, is_supplier, is_marketing, is_read, is_create, is_update, is_delete, is_import, is_export, created_at)
            SELECT 'รายการงานทั้งหมด', 'All Jobs', '/jobs/all', 1, 1, 1, (SELECT id FROM menus WHERE name_th = 'รายการงาน' AND parent_id IS NULL AND deleted_at IS NULL LIMIT 1), 3, FALSE, FALSE, FALSE, FALSE, TRUE, FALSE, TRUE, FALSE, FALSE, FALSE, CURRENT_TIMESTAMP
            WHERE NOT EXISTS (SELECT 1 FROM menus WHERE endpoint = '/jobs/all' AND deleted_at IS NULL);

            -- Ensure Change Password for Everyone
            INSERT INTO menus (name_th, name_en, endpoint, menu_type, open_mode, authentication_mode, parent_id, seq, is_public, is_driver, is_supplier, is_marketing, is_read, is_create, is_update, is_delete, is_import, is_export, created_at)
            SELECT 'เปลี่ยนรหัสผ่าน', 'Change Password', '/change-password', 1, 1, 1, NULL, 90, TRUE, TRUE, TRUE, TRUE, TRUE, FALSE, TRUE, FALSE, FALSE, FALSE, CURRENT_TIMESTAMP
            WHERE NOT EXISTS (SELECT 1 FROM menus WHERE endpoint = '/change-password' AND deleted_at IS NULL);

            INSERT INTO user_menu_permissions (user_id, menu_id, is_read, is_create, is_update, is_delete, is_import, is_export, created_at)
            SELECT u.id, m.id, m.is_read, m.is_create, m.is_update, m.is_delete, m.is_import, m.is_export, CURRENT_TIMESTAMP
            FROM users u
            CROSS JOIN menus m
            WHERE u.role ILIKE 'Admin' AND m.deleted_at IS NULL AND m.endpoint IS NOT NULL
            ON CONFLICT (user_id, menu_id) DO NOTHING;";
        await db.ExecuteAsync(seedAdminMenuPermsSql);
    }
}
