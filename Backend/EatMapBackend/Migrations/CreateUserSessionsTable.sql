-- 創建 UserSessions 表
CREATE TABLE [dbo].[UserSessions](
    [SessionId] [int] IDENTITY(1,1) NOT NULL,
    [MemberId] [int] NOT NULL,
    [TokenHash] [nvarchar](100) NOT NULL,
    [DeviceInfo] [nvarchar](500) NULL,
    [IpAddress] [nvarchar](45) NULL,
    [CreatedAt] [datetime2](7) NOT NULL,
    [LastActivityAt] [datetime2](7) NOT NULL,
    [ExpiresAt] [datetime2](7) NOT NULL,
    [IsLoggedOut] [bit] NOT NULL DEFAULT 0,
    [LoggedOutAt] [datetime2](7) NULL,
    CONSTRAINT [PK_UserSessions] PRIMARY KEY CLUSTERED ([SessionId] ASC),
    CONSTRAINT [FK_UserSessions_Members] FOREIGN KEY([MemberId]) REFERENCES [dbo].[Members] ([MemberID])
);

-- 創建索引以提高查詢效能
CREATE NONCLUSTERED INDEX [IX_UserSessions_MemberId] ON [dbo].[UserSessions]([MemberId]);
CREATE NONCLUSTERED INDEX [IX_UserSessions_TokenHash] ON [dbo].[UserSessions]([TokenHash]);
CREATE NONCLUSTERED INDEX [IX_UserSessions_ExpiresAt] ON [dbo].[UserSessions]([ExpiresAt]);
CREATE NONCLUSTERED INDEX [IX_UserSessions_IsLoggedOut] ON [dbo].[UserSessions]([IsLoggedOut]);

-- 添加註釋
EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'用戶會話管理表，用於追蹤登入狀態和自動登出' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'會話ID，主鍵' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'SessionId';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'會員ID，外鍵關聯到Members表' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'MemberId';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'JWT Token的雜湊值，用於識別會話' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'TokenHash';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'設備資訊（User-Agent等）' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'DeviceInfo';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'IP地址' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'IpAddress';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'會話創建時間' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'CreatedAt';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'最後活動時間' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'LastActivityAt';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'會話過期時間' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'ExpiresAt';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'是否已登出' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'IsLoggedOut';

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'登出時間' , 
    @level0type=N'SCHEMA',
    @level0name=N'dbo', 
    @level1type=N'TABLE',
    @level1name=N'UserSessions', 
    @level2type=N'COLUMN',
    @level2name=N'LoggedOutAt';