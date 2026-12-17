-- Run this in pgAdmin's Query Tool on an empty database called payroll_db.

CREATE TABLE project (
    id_project    SERIAL PRIMARY KEY,
    project_name  VARCHAR(100) NOT NULL,
    client        VARCHAR(100) NOT NULL,
    budget        NUMERIC(14,2) NOT NULL CHECK (budget >= 0)
);

CREATE TABLE developer (
    id_dev              SERIAL PRIMARY KEY,
    dev_name            VARCHAR(100) NOT NULL,
    contract_status     VARCHAR(20) NOT NULL
                        CHECK (contract_status IN ('Permanent', 'Contract', 'Freelance', 'Probation')),
    features_completed  INT NOT NULL DEFAULT 0 CHECK (features_completed >= 0),
    bug_count           INT NOT NULL DEFAULT 0 CHECK (bug_count >= 0)
);

CREATE TABLE assignment (
    id_dev      INT NOT NULL REFERENCES developer(id_dev) ON DELETE CASCADE,
    id_project  INT NOT NULL REFERENCES project(id_project) ON DELETE CASCADE,
    PRIMARY KEY (id_dev, id_project)
);

CREATE OR REPLACE VIEW team_performance_list AS
SELECT d.id_dev, d.dev_name, p.project_name, d.contract_status,
       d.features_completed, d.bug_count
FROM developer d
LEFT JOIN assignment a ON a.id_dev = d.id_dev
LEFT JOIN project p    ON p.id_project = a.id_project
ORDER BY d.id_dev;

CREATE OR REPLACE PROCEDURE insert_developer(
    p_name TEXT, p_project TEXT, p_status TEXT, p_features INT, p_bugs INT)
LANGUAGE plpgsql AS $$
DECLARE v_dev INT; v_proj INT;
BEGIN
    SELECT id_project INTO v_proj FROM project WHERE project_name = p_project;
    IF v_proj IS NULL THEN
        RAISE EXCEPTION 'Project "%" not found', p_project;
    END IF;
    INSERT INTO developer (dev_name, contract_status, features_completed, bug_count)
    VALUES (p_name, p_status, p_features, p_bugs)
    RETURNING id_dev INTO v_dev;
    INSERT INTO assignment (id_dev, id_project) VALUES (v_dev, v_proj);
END $$;

CREATE OR REPLACE PROCEDURE update_developer(
    p_id INT, p_name TEXT, p_project TEXT, p_status TEXT, p_features INT, p_bugs INT)
LANGUAGE plpgsql AS $$
DECLARE v_proj INT;
BEGIN
    UPDATE developer
    SET dev_name = p_name, contract_status = p_status,
        features_completed = p_features, bug_count = p_bugs
    WHERE id_dev = p_id;
    SELECT id_project INTO v_proj FROM project WHERE project_name = p_project;
    IF v_proj IS NOT NULL THEN
        INSERT INTO assignment (id_dev, id_project) VALUES (p_id, v_proj)
        ON CONFLICT DO NOTHING;
    END IF;
END $$;

CREATE OR REPLACE PROCEDURE delete_developer(p_id INT)
LANGUAGE plpgsql AS $$
BEGIN
    DELETE FROM developer WHERE id_dev = p_id;
END $$;

-- Sample data
INSERT INTO project (project_name, client, budget) VALUES
('Web Company Profile', 'CV Sejahtera', 8000000),
('QR Parking System', 'Transportation Agency', 15000000),
('IoT Agriculture App', 'Tani Maju Indonesia', 25000000),
('E-Commerce Startup', 'PT Maju Mundur', 100000000),
('AI Fraud Detection', 'Unicorn Fintech', 150000000);

INSERT INTO developer (dev_name, contract_status, features_completed, bug_count) VALUES
('Andi Pratama',    'Permanent', 24, 5),
('Sari Wulandari',  'Contract',  18, 2),
('Budi Santoso',    'Permanent', 31, 9),
('Dewi Lestari',    'Freelance', 10, 1),
('Rizky Ramadhan',  'Probation',  4, 3),
('Maya Anggraini',  'Contract',  22, 4);

INSERT INTO assignment (id_dev, id_project) VALUES
(1, 1), (1, 4), (2, 1), (3, 5), (3, 4), (4, 3), (5, 2), (6, 2), (6, 5);
