-- Translates the default English menu titles. Titles that an admin already changed do not match and stay as they are.
UPDATE m
SET [MenuTitle] = t.[Albanian]
FROM [dbo].[Menu] m
JOIN (VALUES
    (N'Menus', N'Menytë'),
    (N'All Menu', N'Të gjitha menytë'),
    (N'Menu Group', N'Grupet e Menyve'),
    (N'Users', N'Përdoruesit'),
    (N'All User', N'Të gjithë përdoruesit'),
    (N'Roles', N'Rolet e Përdoruesit'),
    (N'Logs', N'Regjistrat'),
    (N'Browsing Log', N'Regjistri i Shfletimit'),
    (N'Error Log', N'Regjistri i Gabimeve'),
    (N'Dashboard', N'Paneli'),
    (N'App Settings', N'Cilësimet'),
    (N'FAQ', N'Pyetjet e Shpeshta'),
    (N'Contact', N'Kontakti'),
    (N'Candidates', N'Kandidatët'),
    (N'Instructors', N'Instruktorët')
) t ([English], [Albanian]) ON m.[MenuTitle] = t.[English];
