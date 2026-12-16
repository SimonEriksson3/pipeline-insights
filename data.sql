
-- ============================================
-- PROJECTS
-- ============================================

INSERT INTO Projects (project_id, name, status) VALUES
(4, 'Cloud Migration', 'Active'),
(5, 'Payment Gateway', 'Active'),
(6, 'Analytics Dashboard', 'Completed'),
(7, 'Customer Portal', 'Active'),
(8, 'Infrastructure Automation', 'Active'),
(9, 'AI Recommendation Engine', 'Completed');

-- ============================================
-- USERS
-- ============================================

INSERT INTO Users (user_id, username, email) VALUES
(5, 'morgan_dev', 'morgan@example.com'),
(6, 'taylor_qa', 'taylor@example.com'),
(7, 'jordan_ops', 'jordan@example.com'),
(8, 'casey_admin', 'casey@example.com'),
(9, 'riley_data', 'riley@example.com'),
(10, 'sam_engineer', 'sam@example.com');

-- ============================================
-- PIPELINES
-- ============================================

INSERT INTO Pipelines (pipeline_id, project_id, name) VALUES
(6, 4, 'Cloud Deploy'),
(7, 4, 'Infrastructure CI'),
(8, 5, 'Payment API CI'),
(9, 5, 'Payment Integration'),
(10, 6, 'Analytics ETL'),
(11, 6, 'Dashboard Build'),
(12, 7, 'Portal Frontend'),
(13, 7, 'Portal Backend'),
(14, 8, 'Terraform Deploy'),
(15, 9, 'ML Training Pipeline');

-- ============================================
-- PIPELINE STEPS
-- ============================================

INSERT INTO PipelineSteps
(step_id, pipeline_id, step_name, step_order) VALUES
(17, 6, 'Build', 1),
(18, 6, 'Test', 2),
(19, 6, 'Deploy', 3),
(20, 6, 'Health Check', 4),

(21, 7, 'Validate', 1),
(22, 7, 'Plan', 2),
(23, 7, 'Apply', 3),

(24, 8, 'Build', 1),
(25, 8, 'Unit Test', 2),
(26, 8, 'Security Scan', 3),
(27, 8, 'Package', 4),

(28, 9, 'Integration Test', 1),
(29, 9, 'Load Test', 2),
(30, 9, 'Deploy', 3),

(31, 10, 'Extract', 1),
(32, 10, 'Transform', 2),
(33, 10, 'Validate Data', 3),
(34, 10, 'Load', 4),

(35, 11, 'Install Dependencies', 1),
(36, 11, 'Build', 2),
(37, 11, 'Test', 3),
(38, 11, 'Publish', 4),

(39, 12, 'Lint', 1),
(40, 12, 'Build', 2),
(41, 12, 'Test', 3),
(42, 12, 'Deploy', 4),

(43, 13, 'Build', 1),
(44, 13, 'Unit Test', 2),
(45, 13, 'Integration Test', 3),
(46, 13, 'Deploy', 4),

(47, 14, 'Validate', 1),
(48, 14, 'Plan', 2),
(49, 14, 'Apply', 3),
(50, 14, 'Verify', 4),

(51, 15, 'Prepare Dataset', 1),
(52, 15, 'Train Model', 2),
(53, 15, 'Evaluate Model', 3),
(54, 15, 'Register Model', 4);

-- ============================================
-- USER PROJECT RELATIONSHIPS
-- ============================================

INSERT INTO UserProjects (user_id, project_id) VALUES
(1, 4),
(2, 4),
(2, 5),
(3, 5),
(4, 7),
(5, 4),
(5, 5),
(5, 8),
(6, 1),
(6, 2),
(6, 5),
(6, 7),
(7, 4),
(7, 8),
(7, 9),
(8, 3),
(8, 6),
(8, 9),
(9, 3),
(9, 6),
(9, 9),
(10, 1),
(10, 5),
(10, 7),
(10, 8);

-- ============================================
-- RUN HISTORY
-- ============================================

INSERT INTO RunHistory
(run_id, pipeline_id, result, `date`, run_time) VALUES
(11, 1, 'SUCCESS', '2026-11-27 09:00:00', 40.20),
(12, 1, 'SUCCESS', '2026-11-28 09:15:00', 38.70),
(13, 1, 'FAILED', '2026-11-29 10:30:00', 15.40),
(14, 2, 'SUCCESS', '2026-11-27 11:00:00', 63.20),
(15, 2, 'SUCCESS', '2026-11-28 11:20:00', 61.80),
(16, 2, 'FAILED', '2026-11-29 12:00:00', 28.50),
(17, 3, 'SUCCESS', '2026-11-27 13:00:00', 86.30),
(18, 3, 'FAILED', '2026-11-28 13:30:00', 52.10),
(19, 4, 'SUCCESS', '2026-11-27 14:00:00', 75.40),
(20, 4, 'SUCCESS', '2026-11-29 14:15:00', 73.80),
(21, 5, 'FAILED', '2026-11-27 07:30:00', 55.20),
(22, 5, 'SUCCESS', '2026-11-28 07:45:00', 118.40),
(23, 6, 'SUCCESS', '2026-11-27 08:00:00', 91.20),
(24, 6, 'SUCCESS', '2026-11-28 08:30:00', 87.60),
(25, 7, 'FAILED', '2026-11-29 09:00:00', 22.30),
(26, 8, 'SUCCESS', '2026-11-27 10:00:00', 48.70),
(27, 8, 'FAILED', '2026-11-28 10:30:00', 19.60),
(28, 9, 'SUCCESS', '2026-11-27 11:00:00', 67.50),
(29, 9, 'SUCCESS', '2026-11-29 11:30:00', 65.20),
(30, 10, 'SUCCESS', '2026-11-27 06:00:00', 130.40),
(31, 10, 'FAILED', '2026-11-28 06:15:00', 48.20),
(32, 11, 'SUCCESS', '2026-11-27 12:00:00', 35.60),
(33, 11, 'SUCCESS', '2026-11-28 12:30:00', 33.90),
(34, 12, 'SUCCESS', '2026-11-27 13:00:00', 42.80),
(35, 12, 'FAILED', '2026-11-28 13:15:00', 18.70),
(36, 13, 'SUCCESS', '2026-11-27 14:00:00', 59.40),
(37, 13, 'SUCCESS', '2026-11-28 14:30:00', 57.20),
(38, 14, 'SUCCESS', '2026-11-27 15:00:00', 72.60),
(39, 14, 'FAILED', '2026-11-28 15:30:00', 31.20),
(40, 15, 'SUCCESS', '2026-11-27 05:00:00', 240.50),
(41, 15, 'SUCCESS', '2026-11-28 05:15:00', 225.80);

-- ============================================
-- STEP RESULTS
-- ============================================

INSERT INTO ResultForSteps
(result_id, run_id, step_id, status, run_time) VALUES

-- Run 11: Frontend CI - SUCCESS
(33, 11, 1, 'SUCCESS', 12.00),
(34, 11, 2, 'SUCCESS', 16.20),
(35, 11, 3, 'SUCCESS', 12.00),

-- Run 12: Frontend CI - SUCCESS
(36, 12, 1, 'SUCCESS', 11.50),
(37, 12, 2, 'SUCCESS', 15.70),
(38, 12, 3, 'SUCCESS', 11.50),

-- Run 13: Frontend CI - FAILED
(39, 13, 1, 'SUCCESS', 11.80),
(40, 13, 2, 'FAILED', 3.60),
(41, 13, 3, 'SKIPPED', 0.00),

-- Run 14: Backend CI - SUCCESS
(42, 14, 4, 'SUCCESS', 14.80),
(43, 14, 5, 'SUCCESS', 12.00),
(44, 14, 6, 'SUCCESS', 17.50),
(45, 14, 7, 'SUCCESS', 18.90),

-- Run 15: Backend CI - SUCCESS
(46, 15, 4, 'SUCCESS', 14.20),
(47, 15, 5, 'SUCCESS', 11.80),
(48, 15, 6, 'SUCCESS', 17.00),
(49, 15, 7, 'SUCCESS', 18.80),

-- Run 16: Backend CI - FAILED
(50, 16, 4, 'SUCCESS', 14.50),
(51, 16, 5, 'SUCCESS', 8.00),
(52, 16, 6, 'FAILED', 6.00),
(53, 16, 7, 'SKIPPED', 0.00),

-- Run 17: Android Build - SUCCESS
(54, 17, 8, 'SUCCESS', 30.00),
(55, 17, 9, 'SUCCESS', 28.00),
(56, 17, 10, 'SUCCESS', 28.30),

-- Run 18: Android Build - FAILED
(57, 18, 8, 'SUCCESS', 29.00),
(58, 18, 9, 'FAILED', 23.10),
(59, 18, 10, 'SKIPPED', 0.00),

-- Run 19: iOS Build - SUCCESS
(60, 19, 11, 'SUCCESS', 22.00),
(61, 19, 12, 'SUCCESS', 25.00),
(62, 19, 13, 'SUCCESS', 26.00),

-- Run 20: iOS Build - SUCCESS
(63, 20, 11, 'SUCCESS', 21.50),
(64, 20, 12, 'SUCCESS', 24.00),
(65, 20, 13, 'SUCCESS', 28.30),

-- Run 21: ETL Pipeline - FAILED
(66, 21, 14, 'SUCCESS', 42.00),
(67, 21, 15, 'FAILED', 13.20),
(68, 21, 16, 'SKIPPED', 0.00),

-- Run 22: ETL Pipeline - SUCCESS
(69, 22, 14, 'SUCCESS', 41.00),
(70, 22, 15, 'SUCCESS', 35.00),
(71, 22, 16, 'SUCCESS', 42.40),

-- Run 23: Cloud Deploy - SUCCESS
(72, 23, 17, 'SUCCESS', 20.00),
(73, 23, 18, 'SUCCESS', 18.00),
(74, 23, 19, 'SUCCESS', 25.00),
(75, 23, 20, 'SUCCESS', 28.20),

-- Run 24: Cloud Deploy - SUCCESS
(76, 24, 17, 'SUCCESS', 19.00),
(77, 24, 18, 'SUCCESS', 17.00),
(78, 24, 19, 'SUCCESS', 24.00),
(79, 24, 20, 'SUCCESS', 27.60),

-- Run 25: Infrastructure CI - FAILED
(80, 25, 21, 'SUCCESS', 5.00),
(81, 25, 22, 'SUCCESS', 7.30),
(82, 25, 23, 'FAILED', 10.00),

-- Run 26: Payment API CI - SUCCESS
(83, 26, 24, 'SUCCESS', 10.00),
(84, 26, 25, 'SUCCESS', 12.00),
(85, 26, 26, 'SUCCESS', 13.00),
(86, 26, 27, 'SUCCESS', 13.70),

-- Run 27: Payment API CI - FAILED
(87, 27, 24, 'SUCCESS', 9.00),
(88, 27, 25, 'FAILED', 10.60),
(89, 27, 26, 'SKIPPED', 0.00),
(90, 27, 27, 'SKIPPED', 0.00),

-- Run 28: Payment Integration - SUCCESS
(91, 28, 28, 'SUCCESS', 20.00),
(92, 28, 29, 'SUCCESS', 22.00),
(93, 28, 30, 'SUCCESS', 25.50),

-- Run 29: Payment Integration - SUCCESS
(94, 29, 28, 'SUCCESS', 19.00),
(95, 29, 29, 'SUCCESS', 21.00),
(96, 29, 30, 'SUCCESS', 25.20),

-- Run 30: Analytics ETL - SUCCESS
(97, 30, 31, 'SUCCESS', 28.00),
(98, 30, 32, 'SUCCESS', 32.00),
(99, 30, 33, 'SUCCESS', 30.00),
(100, 30, 34, 'SUCCESS', 40.40),

-- Run 31: Analytics ETL - FAILED
(101, 31, 31, 'SUCCESS', 27.00),
(102, 31, 32, 'FAILED', 21.20),
(103, 31, 33, 'SKIPPED', 0.00),
(104, 31, 34, 'SKIPPED', 0.00),

-- Run 32: Dashboard Build - SUCCESS
(105, 32, 35, 'SUCCESS', 5.00),
(106, 32, 36, 'SUCCESS', 12.00),
(107, 32, 37, 'SUCCESS', 8.00),
(108, 32, 38, 'SUCCESS', 10.60),

-- Run 33: Dashboard Build - SUCCESS
(109, 33, 35, 'SUCCESS', 4.50),
(110, 33, 36, 'SUCCESS', 11.50),
(111, 33, 37, 'SUCCESS', 8.00),
(112, 33, 38, 'SUCCESS', 9.90),

-- Run 34: Portal Frontend - SUCCESS
(113, 34, 39, 'SUCCESS', 8.00),
(114, 34, 40, 'SUCCESS', 12.00),
(115, 34, 41, 'SUCCESS', 10.00),
(116, 34, 42, 'SUCCESS', 12.80),

-- Run 35: Portal Frontend - FAILED
(117, 35, 39, 'SUCCESS', 7.00),
(118, 35, 40, 'SUCCESS', 10.00),
(119, 35, 41, 'FAILED', 1.70),
(120, 35, 42, 'SKIPPED', 0.00),

-- Run 36: Portal Backend - SUCCESS
(121, 36, 43, 'SUCCESS', 12.00),
(122, 36, 44, 'SUCCESS', 13.00),
(123, 36, 45, 'SUCCESS', 15.00),
(124, 36, 46, 'SUCCESS', 19.40),

-- Run 37: Portal Backend - SUCCESS
(125, 37, 43, 'SUCCESS', 11.00),
(126, 37, 44, 'SUCCESS', 12.00),
(127, 37, 45, 'SUCCESS', 15.00),
(128, 37, 46, 'SUCCESS', 19.20),

-- Run 38: Terraform Deploy - SUCCESS
(129, 38, 47, 'SUCCESS', 10.00),
(130, 38, 48, 'SUCCESS', 15.00),
(131, 38, 49, 'SUCCESS', 22.00),
(132, 38, 50, 'SUCCESS', 25.60),

-- Run 39: Terraform Deploy - FAILED
(133, 39, 47, 'SUCCESS', 9.00),
(134, 39, 48, 'SUCCESS', 14.00),
(135, 39, 49, 'FAILED', 8.20),
(136, 39, 50, 'SKIPPED', 0.00),

-- Run 40: ML Training Pipeline - SUCCESS
(137, 40, 51, 'SUCCESS', 30.00),
(138, 40, 52, 'SUCCESS', 120.00),
(139, 40, 53, 'SUCCESS', 45.00),
(140, 40, 54, 'SUCCESS', 45.50),

-- Run 41: ML Training Pipeline - SUCCESS
(141, 41, 51, 'SUCCESS', 28.00),
(142, 41, 52, 'SUCCESS', 110.00),
(143, 41, 53, 'SUCCESS', 42.00),
(144, 41, 54, 'SUCCESS', 45.80);
