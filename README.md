Ingresar las siguientes credenciales directamente en la base de datos para crear el usuario administrador



INSERT INTO Users (Username, Email, PasswordHash, RoleId, IsActive, CreatedAt)
VALUES (
    'admin',
    'admin@admin.com',
    '$2a$11$910HEKneMUPCjk0allb31OGSxlw1eZiBAwzn4odFDMeT1gw7JAgs6',
    1,              
    1,
    GETUTCDATE()
);


Procurar ajustar el string de conexion en appsetting.json ConnectionStrings 
