IF NOT EXISTS (SELECT 1 FROM SchoolSettings WHERE SettingKey = 'CurrentSchoolYear')
    INSERT INTO SchoolSettings (SettingKey, SettingValue) VALUES ('CurrentSchoolYear', '2026-2027');