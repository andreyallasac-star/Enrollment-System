IF NOT EXISTS (SELECT 1 FROM SchoolSettings WHERE SettingKey = 'CurrentSchoolYear')
    INSERT INTO SchoolSettings (SettingKey, SettingValue) VALUES ('CurrentSchoolYear', '2026-2027');

IF NOT EXISTS (SELECT 1 FROM SchoolSettings WHERE SettingKey = 'StandardEnrollmentFee')
    INSERT INTO SchoolSettings (SettingKey, SettingValue) VALUES ('StandardEnrollmentFee', '2000.00');