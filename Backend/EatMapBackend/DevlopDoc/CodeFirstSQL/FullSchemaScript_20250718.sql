IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [AdvancePayment] (
        [AdvancePaymentID] int NOT NULL IDENTITY,
        [AdvanceCost] int NOT NULL,
        [IsActive] int NOT NULL,
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        [LastModifiedBy] nvarchar(50) NOT NULL,
        [UpdatedDate] datetime NOT NULL,
        CONSTRAINT [PK__AdvanceP__3F4440187412CDEC] PRIMARY KEY ([AdvancePaymentID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [AutoGenerateTime] (
        [AutoGenerateTimeID] int NOT NULL IDENTITY,
        [RestaurantID] int NOT NULL,
        [AutoGDate] date NOT NULL,
        [AutoGTime] time NOT NULL,
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        [LastModifiedBy] nvarchar(50) NOT NULL,
        [UpdatedDate] datetime NOT NULL,
        CONSTRAINT [PK__AutoGene__5BAA9971FA663653] PRIMARY KEY ([AutoGenerateTimeID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [AvailableDateTimeSlot] (
        [AvailableDateTimeID] int NOT NULL IDENTITY,
        [RestaurantID] int NOT NULL,
        [AvailableDate] datetime NOT NULL,
        [AvailableTime] time NOT NULL,
        [MaxGuests] int NOT NULL,
        [IsActive] int NOT NULL,
        [ReservePeriod] int NULL,
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        [LastModifiedBy] nvarchar(50) NOT NULL,
        [UpdatedDate] datetime NOT NULL,
        CONSTRAINT [PK__Availabl__C24EA256206D2DFA] PRIMARY KEY ([AvailableDateTimeID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Categories] (
        [CategoryID] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(50) NOT NULL,
        [CreatedDate] datetime2(3) NOT NULL DEFAULT ((sysutcdatetime())),
        CONSTRAINT [PK__Categori__19093A2B9CC52401] PRIMARY KEY ([CategoryID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Comment] (
        [CommentID] int NOT NULL IDENTITY,
        [RestaurantID] int NULL,
        [MemberID] int NULL,
        [Title] nvarchar(255) NULL,
        [Content] nvarchar(max) NULL,
        [EnviromentStar] int NULL,
        [FoodStar] int NULL,
        [ServiceStar] int NULL,
        [MoneyRange] int NULL,
        [CommentDate] datetime NULL DEFAULT ((getdate())),
        [State] bit NULL DEFAULT CAST(1 AS bit),
        [StateReason] nvarchar(255) NULL,
        [CommentPhotoID] int NULL,
        [ParentCommentID] int NULL,
        [Good] int NULL DEFAULT 0,
        [PointLogID] int NULL,
        CONSTRAINT [PK__Comment__C3B4DFAAEF29156B] PRIMARY KEY ([CommentID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [CommentLikes] (
        [CommentLikeID] int NOT NULL IDENTITY,
        [CommentID] int NULL,
        [MemberID] int NULL,
        [LikedDate] datetime NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__CommentL__D36E159DD32937EA] PRIMARY KEY ([CommentLikeID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [CommentMentions] (
        [MentionID] int NOT NULL IDENTITY,
        [CommentID] int NULL,
        [MentionedMemberID] int NULL,
        CONSTRAINT [PK__CommentM__5D91623C101D9835] PRIMARY KEY ([MentionID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [CommentPhotos] (
        [CommentPhotoID] int NOT NULL IDENTITY,
        [CommentID] int NULL,
        [PhotoURL] nvarchar(500) NULL,
        [IsPrimary] bit NULL DEFAULT CAST(0 AS bit),
        [UploadDate] datetime NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__CommentP__90AB860A1628750A] PRIMARY KEY ([CommentPhotoID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [CommentSaves] (
        [SaveID] int NOT NULL IDENTITY,
        [CommentID] int NULL,
        [MemberID] int NULL,
        [SavedDate] datetime NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__CommentS__1450D386D62640B2] PRIMARY KEY ([SaveID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [ItemOption] (
        [ItemOptionID] int NOT NULL IDENTITY,
        [OptionGroupID] int NOT NULL,
        [OptionName] nvarchar(100) NOT NULL,
        [Price] int NOT NULL,
        [IsDefault] bit NOT NULL,
        [SortOrder] int NULL DEFAULT 100,
        [CreatedAt] datetime NULL DEFAULT ((getdate())),
        [UpdatedAt] datetime NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__ItemOpti__7B0BFF73F74C8827] PRIMARY KEY ([ItemOptionID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [ItemOptionGroup] (
        [OptionGroupID] int NOT NULL IDENTITY,
        [GroupName] nvarchar(100) NOT NULL,
        [Description] nvarchar(255) NULL,
        [SelectionType] nvarchar(20) NULL DEFAULT N'multiple',
        [MaxSelectable] int NULL,
        [SortOrder] int NULL DEFAULT 100,
        [CreatedAt] datetime NULL DEFAULT ((getdate())),
        [UpdatedAt] datetime NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__ItemOpti__155729ABF7F3230F] PRIMARY KEY ([OptionGroupID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MemberActionLog] (
        [LogID] int NOT NULL IDENTITY,
        [MemberID] int NULL,
        [Action] nvarchar(50) NOT NULL,
        [Description] nvarchar(400) NULL,
        [TargetType] nvarchar(50) NULL,
        [TargetId] int NULL,
        [IP] nvarchar(40) NULL,
        [UserAgent] nvarchar(200) NULL,
        [Status] nvarchar(20) NULL DEFAULT N'Success',
        [CreatedDate] datetime2 NOT NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__MemberAc__5E5499A87AD05985] PRIMARY KEY ([LogID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MemberAppeal] (
        [AppealID] int NOT NULL IDENTITY,
        [MemberID] int NOT NULL,
        [Type] nvarchar(30) NOT NULL,
        [Subject] nvarchar(100) NOT NULL,
        [Reason] nvarchar(400) NOT NULL,
        [Status] nvarchar(20) NOT NULL DEFAULT N'Pending',
        [AdminResponse] nvarchar(400) NULL,
        [ProcessedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT ((getdate())),
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK__MemberAp__BB684E106C950F1A] PRIMARY KEY ([AppealID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MemberBlacklist] (
        [BlacklistID] int NOT NULL IDENTITY,
        [MemberID] int NOT NULL,
        [Reason] nvarchar(255) NOT NULL,
        [BannedDate] datetime2(0) NOT NULL DEFAULT ((getdate())),
        [ExpireDate] datetime2(0) NULL,
        [Status] nvarchar(20) NULL DEFAULT N'Active',
        [Notes] nvarchar(255) NULL,
        CONSTRAINT [PK__MemberBl__AFDBF4380E9F927F] PRIMARY KEY ([BlacklistID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MemberLevelConfig] (
        [LevelID] int NOT NULL,
        [LevelName] nvarchar(50) NOT NULL,
        [MinPoints] int NOT NULL,
        [Benefits] nvarchar(400) NULL,
        [Description] nvarchar(200) NULL,
        CONSTRAINT [PK__MemberLe__09F03C060F597B6E] PRIMARY KEY ([LevelID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MemberLogins] (
        [MemberLoginID] int NOT NULL IDENTITY,
        [MemberID] int NOT NULL,
        [LoginProvider] nvarchar(20) NOT NULL,
        [ProviderKey] nvarchar(100) NOT NULL,
        [PasswordHash] nvarchar(255) NULL,
        [Verified] bit NOT NULL,
        [BindDate] datetime2(3) NOT NULL DEFAULT ((getdate())),
        [BiometricType] nvarchar(20) NULL,
        [BiometricTemplate] nvarchar(max) NULL,
        [DeviceId] nvarchar(100) NULL,
        [BiometricHash] nvarchar(255) NULL,
        [IsLocked] bit NOT NULL,
        [LockoutEnd] datetime2 NULL,
        [FailedLoginAttempts] int NOT NULL,
        CONSTRAINT [PK__MemberLo__9DD8BCAA335490FB] PRIMARY KEY ([MemberLoginID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MemberPointLog] (
        [PointLogID] int NOT NULL IDENTITY,
        [MemberID] int NOT NULL,
        [Points] int NOT NULL,
        [Type] nvarchar(30) NOT NULL,
        [Description] nvarchar(255) NULL,
        [BalanceBefore] int NOT NULL,
        [BalanceAfter] int NOT NULL,
        [ExpireDate] datetime2 NULL,
        [Status] nvarchar(20) NULL DEFAULT N'Active',
        [SourceID] int NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__MemberPo__7C0BC9B0143354E8] PRIMARY KEY ([PointLogID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Members] (
        [MemberID] int NOT NULL IDENTITY,
        [Nickname] nvarchar(50) NOT NULL,
        [Phone] varchar(25) NOT NULL,
        [Avatar] nvarchar(255) NULL,
        [Avatar_border_color] nvarchar(255) NULL,
        [RegisterDate] datetime2(0) NOT NULL DEFAULT ((getdate())),
        [BirthDate] datetime2 NULL,
        [Points] int NOT NULL,
        [Level] int NOT NULL DEFAULT 1,
        [LastLoginDate] datetime2(0) NULL,
        [StatusID] int NOT NULL DEFAULT 1,
        [IsTemp] bit NOT NULL,
        [Note] nvarchar(255) NULL,
        CONSTRAINT [PK__Members__0CF04B38AA3912EC] PRIMARY KEY ([MemberID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Menu] (
        [MenuID] int NOT NULL IDENTITY,
        [RestaurantID] int NOT NULL,
        [MenuCategoryID] int NULL,
        [Name] nvarchar(150) NOT NULL,
        [Description] nvarchar(max) NULL,
        [Price] int NOT NULL,
        [IsAvailable] bit NOT NULL DEFAULT CAST(1 AS bit),
        [ImageURL] nvarchar(max) NULL,
        [SortOrder] int NULL DEFAULT 100,
        [CreatedAt] datetime NULL DEFAULT ((getdate())),
        [UpdatedAt] datetime NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__Menu__C99ED250CDDF240D] PRIMARY KEY ([MenuID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MenuCategories] (
        [MenuCategoryID] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(50) NOT NULL,
        CONSTRAINT [PK__MenuCate__5AF617DB68D49A23] PRIMARY KEY ([MenuCategoryID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MenuOptionGroup] (
        [MenuID] int NOT NULL,
        [OptionGroupID] int NOT NULL,
        CONSTRAINT [PK__MenuOpti__68CBA0CAE2549095] PRIMARY KEY ([MenuID], [OptionGroupID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Notifications] (
        [NotificationID] int NOT NULL IDENTITY,
        [ReceiverMemberID] int NOT NULL,
        [SenderMemberID] int NULL,
        [SenderType] nvarchar(20) NOT NULL DEFAULT N'System',
        [NotificationType] nvarchar(30) NOT NULL,
        [Title] nvarchar(100) NOT NULL,
        [Content] nvarchar(400) NOT NULL,
        [TargetType] nvarchar(50) NULL,
        [TargetID] int NULL,
        [IsRead] bit NOT NULL,
        [ReadDate] datetime2 NULL,
        [IsPush] bit NOT NULL DEFAULT CAST(1 AS bit),
        [IsEmail] bit NOT NULL,
        [IsSMS] bit NOT NULL,
        [PushStatus] nvarchar(20) NULL,
        [EmailStatus] nvarchar(20) NULL,
        [SMSStatus] nvarchar(20) NULL,
        [Priority] int NOT NULL DEFAULT 1,
        [ExpireDate] datetime2 NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT ((getdate())),
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK__Notifica__20CF2E325E447310] PRIMARY KEY ([NotificationID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [OrderDetail] (
        [OrderDetailID] int NOT NULL IDENTITY,
        [OrderID] int NOT NULL,
        [MenuID] int NOT NULL,
        [MenuNameSnapshot] nvarchar(150) NOT NULL,
        [Quantity] int NOT NULL,
        [Note] nvarchar(255) NULL,
        [UnitPriceSnapshot] int NOT NULL,
        CONSTRAINT [PK__OrderDet__D3B9D30C61C7A494] PRIMARY KEY ([OrderDetailID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [OrderDetailOption] (
        [OrderDetailID] int NOT NULL,
        [ItemOptionID] int NOT NULL,
        [Quantity] int NOT NULL DEFAULT 1,
        [PriceSnapshot] int NOT NULL,
        [Note] nvarchar(255) NULL,
        CONSTRAINT [PK__OrderDet__F4096CFBFE62B542] PRIMARY KEY ([OrderDetailID], [ItemOptionID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Orders] (
        [OrderID] int NOT NULL IDENTITY,
        [MemberID] int NOT NULL,
        [RestaurantID] int NOT NULL,
        [OrderTime] datetime NOT NULL DEFAULT ((getdate())),
        [TotalAmount] int NOT NULL,
        [IsPaid] bit NOT NULL,
        [PaymentMethod] nvarchar(50) NULL,
        [PaymentStatus] nvarchar(50) NULL DEFAULT N'Pending',
        [OrderStatus] nvarchar(50) NULL DEFAULT N'Pending',
        [CreatedAt] datetime NULL DEFAULT ((getdate())),
        [UpdatedAt] datetime NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__Orders__C3905BAFEE49ED40] PRIMARY KEY ([OrderID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [PaymentLog] (
        [PaymentLogID] int NOT NULL IDENTITY,
        [OrderID] int NOT NULL,
        [MemberID] int NOT NULL,
        [Amount] int NOT NULL,
        [PaymentMethod] nvarchar(50) NOT NULL,
        [PaymentStatus] nvarchar(20) NOT NULL,
        [TransactionNo] nvarchar(100) NULL,
        [PaidAt] datetime NULL,
        [Description] nvarchar(255) NULL,
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__PaymentL__AD34BBA350180E0D] PRIMARY KEY ([PaymentLogID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Policy] (
        [PolicyID] int NOT NULL IDENTITY,
        [PolicyName] nvarchar(50) NOT NULL,
        [PolicyDescription] nvarchar(255) NULL,
        [PolicyPhoto] nvarchar(100) NULL,
        [CreatedDate] datetime2(3) NOT NULL DEFAULT ((sysutcdatetime())),
        [UpdatedDate] datetime2(3) NULL,
        CONSTRAINT [PK__Policy__2E1339444BFD4609] PRIMARY KEY ([PolicyID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Report] (
        [ReportID] int NOT NULL IDENTITY,
        [ReportType] nvarchar(100) NULL,
        [CommentID] int NULL,
        [MemberID] int NULL,
        [ReportDate] datetime NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__Report__D5BD48E50D40EC09] PRIMARY KEY ([ReportID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Reservation] (
        [ReservationID] int NOT NULL IDENTITY,
        [MemberID] int NOT NULL,
        [RestaurantID] int NOT NULL,
        [ReserveDate] date NOT NULL,
        [ReserveTime] time NOT NULL,
        [ReserveNumber] int NOT NULL,
        [ReserveNote] nvarchar(200) NULL,
        [ReserveStatus] int NULL,
        [Phone] nvarchar(20) NOT NULL,
        [CancelReason] nvarchar(100) NULL,
        [CancelDate] datetime NULL,
        [IsConfirmed] bit NOT NULL,
        [ConfirmedDate] datetime NULL,
        [ConfirmedBy] nvarchar(50) NULL,
        [AdvancePay] bit NOT NULL,
        [AdvancePaymentID] int NULL,
        [PaymentOrderNo] nvarchar(50) NULL,
        [PaymentStatus] int NULL,
        [PaymentDate] datetime NULL,
        [PaymentResponse] nvarchar(max) NULL,
        [IsActive] int NOT NULL,
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        [LastModifiedBy] nvarchar(50) NOT NULL,
        [UpdatedDate] datetime NOT NULL,
        CONSTRAINT [PK__Reservat__B7EE5F04AE7B724C] PRIMARY KEY ([ReservationID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [RestaurantCalendar] (
        [CalendarID] int NOT NULL IDENTITY,
        [RestaurantID] int NOT NULL,
        [EventDate] date NOT NULL,
        [StartTime] time(0) NULL,
        [EndTime] time(0) NULL,
        [EventType] nvarchar(30) NOT NULL,
        [Description] nvarchar(255) NULL,
        [CreatedDate] datetime2(3) NOT NULL DEFAULT ((sysutcdatetime())),
        [UpdatedDate] datetime2(3) NULL,
        CONSTRAINT [PK__Restaura__53CFDBADBEDECBD6] PRIMARY KEY ([CalendarID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [RestaurantCategoryMap] (
        [RestaurantID] int NOT NULL,
        [CategoryID] int NOT NULL,
        CONSTRAINT [PK__Restaura__26D5DF17139AC6CD] PRIMARY KEY ([RestaurantID], [CategoryID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [RestaurantDescriptions] (
        [DescriptionID] int NOT NULL IDENTITY,
        [RestaurantID] int NOT NULL,
        [DescriptionText] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2(3) NOT NULL DEFAULT ((sysutcdatetime())),
        [UpdatedDate] datetime2(3) NULL,
        CONSTRAINT [PK__Restaura__A58A9FEB44866365] PRIMARY KEY ([DescriptionID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [RestaurantHours] (
        [RestaurantHourID] int NOT NULL IDENTITY,
        [RestaurantID] int NOT NULL,
        [WeekDay] int NOT NULL,
        [OpenTime] time(0) NOT NULL,
        [CloseTime] time(0) NOT NULL,
        [Note] nvarchar(255) NULL,
        CONSTRAINT [PK__Restaura__C983534BAE931A72] PRIMARY KEY ([RestaurantHourID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [RestaurantPhotos] (
        [PhotoID] int NOT NULL IDENTITY,
        [RestaurantID] int NOT NULL,
        [PhotoUrl] nvarchar(max) NOT NULL,
        [IsPrimary] bit NOT NULL,
        [UploadedDate] datetime2(3) NOT NULL DEFAULT ((sysutcdatetime())),
        CONSTRAINT [PK__Restaura__21B7B58208ABDB9D] PRIMARY KEY ([PhotoID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [RestaurantPolicyMap] (
        [RestaurantID] int NOT NULL,
        [PolicyID] int NOT NULL,
        CONSTRAINT [PK__Restaura__D5A47F21F68F3AC8] PRIMARY KEY ([RestaurantID], [PolicyID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Restaurants] (
        [RestaurantID] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Address] nvarchar(150) NOT NULL,
        [Latitude] decimal(9,6) NOT NULL,
        [Longitude] decimal(9,6) NOT NULL,
        [Phone] nvarchar(20) NOT NULL,
        [PriceRange] nvarchar(10) NOT NULL,
        [ServiceMode] nvarchar(50) NOT NULL,
        [CreatedDate] datetime2(3) NOT NULL DEFAULT ((sysutcdatetime())),
        [LastModifiedBy] nvarchar(50) NULL,
        [UpdatedDate] datetime2(3) NULL,
        [IsActive] nvarchar(20) NOT NULL DEFAULT N'Active',
        CONSTRAINT [PK__Restaura__87454CB51E6D8DA7] PRIMARY KEY ([RestaurantID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [RestaurantStaff] (
        [RestaurantStaffID] int NOT NULL IDENTITY,
        [MemberID] int NOT NULL,
        [RestaurantID] int NOT NULL,
        [StaffRoleID] int NOT NULL,
        [JoinedDate] datetime2 NOT NULL DEFAULT ((getdate())),
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Note] nvarchar(200) NULL,
        CONSTRAINT [PK__Restaura__BB6B2F42DBA77CDB] PRIMARY KEY ([RestaurantStaffID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [RestaurantStaffRole] (
        [StaffRoleID] int NOT NULL IDENTITY,
        [RoleName] nvarchar(50) NOT NULL,
        [Permission] nvarchar(max) NULL,
        [Description] nvarchar(200) NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK__Restaura__10792D716E02AD1F] PRIMARY KEY ([StaffRoleID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Roles] (
        [RoleID] int NOT NULL,
        [RoleName] nvarchar(50) NOT NULL,
        [Level] int NOT NULL DEFAULT 1,
        [Permissions] nvarchar(max) NULL,
        [Description] nvarchar(255) NULL,
        [Status] nvarchar(20) NULL DEFAULT N'Active',
        [CreatedDate] datetime2 NOT NULL DEFAULT ((getdate())),
        [UpdatedDate] datetime2 NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__Roles__8AFACE3A65175E88] PRIMARY KEY ([RoleID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [Status] (
        [StatusID] int NOT NULL,
        [StatusName] nvarchar(50) NOT NULL,
        [Description] nvarchar(255) NULL,
        CONSTRAINT [PK__Status__C8EE204322EC8D93] PRIMARY KEY ([StatusID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [SystemLog] (
        [Id] int NOT NULL IDENTITY,
        [LogType] nvarchar(50) NOT NULL,
        [Message] nvarchar(max) NOT NULL,
        [OperatorId] int NULL,
        [OperatorName] nvarchar(50) NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT ((getdate())),
        [IpAddress] nvarchar(50) NULL,
        CONSTRAINT [PK__SystemLo__3214EC0759A3C7C9] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [VerificationCode] (
        [Id] int NOT NULL IDENTITY,
        [Target] nvarchar(255) NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Type] nvarchar(50) NOT NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT ((getdate())),
        [ExpireDate] datetime2 NOT NULL DEFAULT ((dateadd(minute,5,getdate()))),
        [IsUsed] bit NOT NULL DEFAULT CAST(0 AS bit),
        CONSTRAINT [PK_VerificationCode] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE TABLE [MemberRoles] (
        [MemberRoleID] int NOT NULL IDENTITY,
        [MemberID] int NOT NULL,
        [RoleID] int NOT NULL,
        [EffectiveDate] datetime2 NOT NULL DEFAULT ((getdate())),
        [ExpireDate] datetime2 NULL,
        [Status] nvarchar(20) NOT NULL DEFAULT N'Active',
        [CreatedDate] datetime2 NOT NULL DEFAULT ((getdate())),
        [UpdatedDate] datetime2 NULL DEFAULT ((getdate())),
        [Note] nvarchar(255) NULL,
        CONSTRAINT [PK__MemberRo__673C22CB11B6E552] PRIMARY KEY ([MemberRoleID]),
        CONSTRAINT [FK_MemberRoles_Members_MemberID] FOREIGN KEY ([MemberID]) REFERENCES [Members] ([MemberID]) ON DELETE CASCADE,
        CONSTRAINT [FK_MemberRoles_Roles_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [Roles] ([RoleID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Comment_CommentDate] ON [Comment] ([CommentDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Comment_MemberID] ON [Comment] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Comment_RestaurantID] ON [Comment] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Comment_State] ON [Comment] ([State]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberActionLog_Action] ON [MemberActionLog] ([Action]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberActionLog_CreatedDate] ON [MemberActionLog] ([CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberActionLog_MemberID] ON [MemberActionLog] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberAppeal_MemberID] ON [MemberAppeal] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberAppeal_ProcessedBy] ON [MemberAppeal] ([ProcessedBy]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberAppeal_Status] ON [MemberAppeal] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberBlacklist_MemberID] ON [MemberBlacklist] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberBlacklist_Status] ON [MemberBlacklist] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberLogins_LoginProvider] ON [MemberLogins] ([LoginProvider]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberLogins_MemberID] ON [MemberLogins] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberLogins_ProviderKey] ON [MemberLogins] ([ProviderKey]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberLogins_Verified] ON [MemberLogins] ([Verified]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE UNIQUE INDEX [UK_MemberLogins_Provider] ON [MemberLogins] ([MemberID], [LoginProvider], [ProviderKey]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberPointLog_CreatedDate] ON [MemberPointLog] ([CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberPointLog_MemberID] ON [MemberPointLog] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberPointLog_Type] ON [MemberPointLog] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberRoles_EffectiveDate] ON [MemberRoles] ([EffectiveDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberRoles_MemberID] ON [MemberRoles] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberRoles_RoleID] ON [MemberRoles] ([RoleID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_MemberRoles_Status] ON [MemberRoles] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Members_Level] ON [Members] ([Level]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Members_Phone] ON [Members] ([Phone]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Members_RegisterDate] ON [Members] ([RegisterDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Members_StatusID] ON [Members] ([StatusID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_CreatedDate] ON [Notifications] ([CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_ExpireDate] ON [Notifications] ([ExpireDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_IsRead] ON [Notifications] ([IsRead]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_Member_Unread] ON [Notifications] ([ReceiverMemberID], [IsRead], [CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_NotificationType] ON [Notifications] ([NotificationType]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_Priority] ON [Notifications] ([Priority]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_ReceiverMemberID] ON [Notifications] ([ReceiverMemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_SenderMemberID] ON [Notifications] ([SenderMemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Notifications_Target] ON [Notifications] ([TargetType], [TargetID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Orders_MemberID] ON [Orders] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Orders_OrderStatus] ON [Orders] ([OrderStatus]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Orders_OrderTime] ON [Orders] ([OrderTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Orders_PaymentStatus] ON [Orders] ([PaymentStatus]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Orders_RestaurantID] ON [Orders] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Reservation_MemberID] ON [Reservation] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Reservation_ReserveDate] ON [Reservation] ([ReserveDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Reservation_ReserveStatus] ON [Reservation] ([ReserveStatus]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Reservation_RestaurantID] ON [Reservation] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Restaurants_CreatedDate] ON [Restaurants] ([CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Restaurants_IsActive] ON [Restaurants] ([IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_Restaurants_Location] ON [Restaurants] ([Latitude], [Longitude]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_RestaurantStaff_MemberID] ON [RestaurantStaff] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_RestaurantStaff_RestaurantID] ON [RestaurantStaff] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE INDEX [IX_RestaurantStaff_StaffRoleID] ON [RestaurantStaff] ([StaffRoleID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    CREATE UNIQUE INDEX [UQ__Roles__8A2B616064E23791] ON [Roles] ([RoleName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250709085259_AddVerificationCodeTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250709085259_AddVerificationCodeTable', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250710081518_AddRoleCodeToRolesTable'
)
BEGIN
    ALTER TABLE [Roles] ADD [RoleCode] nvarchar(50) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250710081518_AddRoleCodeToRolesTable'
)
BEGIN
    CREATE UNIQUE INDEX [UQ__Roles__RoleCode] ON [Roles] ([RoleCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250710081518_AddRoleCodeToRolesTable'
)
BEGIN
    ALTER TABLE [Comment] ADD CONSTRAINT [FK_Comment_Restaurants_RestaurantID] FOREIGN KEY ([RestaurantID]) REFERENCES [Restaurants] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250710081518_AddRoleCodeToRolesTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250710081518_AddRoleCodeToRolesTable', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    EXEC sp_rename N'[Comment].[EnviromentStar]', N'EnvironmentStar', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [ItemOption] ADD [MenuId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    CREATE INDEX [IX_RestaurantPhotos_RestaurantID] ON [RestaurantPhotos] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    CREATE INDEX [IX_RestaurantHours_RestaurantID] ON [RestaurantHours] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    CREATE INDEX [IX_RestaurantDescriptions_RestaurantID] ON [RestaurantDescriptions] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    CREATE INDEX [IX_RestaurantCategoryMap_CategoryID] ON [RestaurantCategoryMap] ([CategoryID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    CREATE INDEX [IX_Menu_RestaurantID] ON [Menu] ([RestaurantID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    CREATE INDEX [IX_ItemOption_MenuId] ON [ItemOption] ([MenuId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [Comment] ADD CONSTRAINT [FK_Comment_Members_MemberID] FOREIGN KEY ([MemberID]) REFERENCES [Members] ([MemberID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [ItemOption] ADD CONSTRAINT [FK_ItemOption_Menu_MenuId] FOREIGN KEY ([MenuId]) REFERENCES [Menu] ([MenuID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [Menu] ADD CONSTRAINT [FK_Menu_Restaurants_RestaurantID] FOREIGN KEY ([RestaurantID]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [RestaurantCategoryMap] ADD CONSTRAINT [FK_RestaurantCategoryMap_Categories_CategoryID] FOREIGN KEY ([CategoryID]) REFERENCES [Categories] ([CategoryID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [RestaurantCategoryMap] ADD CONSTRAINT [FK_RestaurantCategoryMap_Restaurants_RestaurantID] FOREIGN KEY ([RestaurantID]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [RestaurantDescriptions] ADD CONSTRAINT [FK_RestaurantDescriptions_Restaurants_RestaurantID] FOREIGN KEY ([RestaurantID]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [RestaurantHours] ADD CONSTRAINT [FK_RestaurantHours_Restaurants_RestaurantID] FOREIGN KEY ([RestaurantID]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    ALTER TABLE [RestaurantPhotos] ADD CONSTRAINT [FK_RestaurantPhotos_Restaurants_RestaurantID] FOREIGN KEY ([RestaurantID]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250712051413_RenameEnviromentStarToEnvironmentStar'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250712051413_RenameEnviromentStarToEnvironmentStar', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713024625_AddRestaurantManagerApplicationTable'
)
BEGIN
    CREATE TABLE [RestaurantManagerApplication] (
        [ApplicationId] int NOT NULL IDENTITY,
        [MemberId] int NOT NULL,
        [RestaurantName] nvarchar(100) NOT NULL,
        [Address] nvarchar(150) NOT NULL,
        [Phone] nvarchar(20) NOT NULL,
        [Status] nvarchar(10) NOT NULL DEFAULT N'Pending',
        [SubmittedAt] datetime2 NOT NULL DEFAULT ((getdate())),
        [ReviewedBy] int NULL,
        [ReviewedAt] datetime2 NULL,
        [RejectReason] nvarchar(500) NULL,
        CONSTRAINT [PK_RestaurantManagerApplication] PRIMARY KEY ([ApplicationId]),
        CONSTRAINT [FK_RestaurantManagerApplication_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([MemberID]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713024625_AddRestaurantManagerApplicationTable'
)
BEGIN
    CREATE INDEX [IX_RestaurantManagerApplication_MemberId] ON [RestaurantManagerApplication] ([MemberId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713024625_AddRestaurantManagerApplicationTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250713024625_AddRestaurantManagerApplicationTable', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713040134_AddNormalizedPhoneToApplicationsAndRestaurants'
)
BEGIN
    ALTER TABLE [Restaurants] ADD [NormalizedPhone] nvarchar(20) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713040134_AddNormalizedPhoneToApplicationsAndRestaurants'
)
BEGIN
    ALTER TABLE [RestaurantManagerApplication] ADD [NormalizedPhone] nvarchar(20) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713040134_AddNormalizedPhoneToApplicationsAndRestaurants'
)
BEGIN
    CREATE INDEX [IX_Restaurants_NormalizedPhone] ON [Restaurants] ([NormalizedPhone]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713040134_AddNormalizedPhoneToApplicationsAndRestaurants'
)
BEGIN
    CREATE INDEX [IX_RestaurantManagerApplication_NormalizedPhone] ON [RestaurantManagerApplication] ([NormalizedPhone]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713040134_AddNormalizedPhoneToApplicationsAndRestaurants'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250713040134_AddNormalizedPhoneToApplicationsAndRestaurants', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713051957_FixNormalizedPhoneMigration'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250713051957_FixNormalizedPhoneMigration', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713090042_SetRestaurantIsActiveDefaultToInactive'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Restaurants]') AND [c].[name] = N'IsActive');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Restaurants] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [Restaurants] ADD DEFAULT N'Inactive' FOR [IsActive];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713090042_SetRestaurantIsActiveDefaultToInactive'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RestaurantManagerApplication]') AND [c].[name] = N'RejectReason');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [RestaurantManagerApplication] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [RestaurantManagerApplication] ALTER COLUMN [RejectReason] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713090042_SetRestaurantIsActiveDefaultToInactive'
)
BEGIN
    ALTER TABLE [RestaurantStaff] ADD CONSTRAINT [FK_RestaurantStaff_Restaurants_RestaurantID] FOREIGN KEY ([RestaurantID]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250713090042_SetRestaurantIsActiveDefaultToInactive'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250713090042_SetRestaurantIsActiveDefaultToInactive', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Restaurants]') AND [c].[name] = N'LastModifiedBy');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Restaurants] DROP CONSTRAINT [' + @var2 + '];');
    EXEC(N'UPDATE [Restaurants] SET [LastModifiedBy] = N'''' WHERE [LastModifiedBy] IS NULL');
    ALTER TABLE [Restaurants] ALTER COLUMN [LastModifiedBy] nvarchar(50) NOT NULL;
    ALTER TABLE [Restaurants] ADD DEFAULT N'' FOR [LastModifiedBy];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE TABLE [TimeSlot] (
        [Id] int NOT NULL IDENTITY,
        [RestaurantId] int NOT NULL,
        [StartTime] datetime2 NOT NULL,
        [AvailableSeats] int NOT NULL,
        [BookedSeats] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_TimeSlot] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TimeSlot_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE TABLE [ReservationNew] (
        [Id] int NOT NULL IDENTITY,
        [MemberId] int NOT NULL,
        [RestaurantId] int NOT NULL,
        [ReservationTime] datetime2 NOT NULL,
        [PartySize] int NOT NULL,
        [Status] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [SpecialRequests] nvarchar(500) NULL,
        [CancelReason] nvarchar(500) NULL,
        [CancelledAt] datetime2 NULL,
        [TimeSlotId] int NULL,
        CONSTRAINT [PK_ReservationNew] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ReservationNew_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([MemberID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ReservationNew_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ReservationNew_TimeSlot_TimeSlotId] FOREIGN KEY ([TimeSlotId]) REFERENCES [TimeSlot] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE TABLE [NotificationNew] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Message] nvarchar(500) NOT NULL,
        [Type] int NOT NULL,
        [Status] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [SentAt] datetime2 NULL,
        [ErrorMessage] nvarchar(500) NULL,
        [ReservationId] int NOT NULL,
        CONSTRAINT [PK_NotificationNew] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_NotificationNew_Members_UserId] FOREIGN KEY ([UserId]) REFERENCES [Members] ([MemberID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_NotificationNew_ReservationNew_ReservationId] FOREIGN KEY ([ReservationId]) REFERENCES [ReservationNew] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE TABLE [Payment] (
        [Id] int NOT NULL IDENTITY,
        [ReservationId] int NOT NULL,
        [TransactionId] nvarchar(100) NOT NULL,
        [Amount] decimal(10,2) NOT NULL,
        [Status] int NOT NULL,
        [Type] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [ECPayResponse] nvarchar(2000) NULL,
        CONSTRAINT [PK_Payment] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Payment_ReservationNew_ReservationId] FOREIGN KEY ([ReservationId]) REFERENCES [ReservationNew] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_NotificationNew_ReservationId] ON [NotificationNew] ([ReservationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_NotificationNew_Status] ON [NotificationNew] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_NotificationNew_Type] ON [NotificationNew] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_NotificationNew_UserId] ON [NotificationNew] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_Payment_ReservationId] ON [Payment] ([ReservationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_Payment_Status] ON [Payment] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_Payment_TransactionId] ON [Payment] ([TransactionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_Payment_Type] ON [Payment] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_ReservationNew_MemberId] ON [ReservationNew] ([MemberId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_ReservationNew_ReservationTime] ON [ReservationNew] ([ReservationTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_ReservationNew_Restaurant_Time] ON [ReservationNew] ([RestaurantId], [ReservationTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_ReservationNew_RestaurantId] ON [ReservationNew] ([RestaurantId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_ReservationNew_Status] ON [ReservationNew] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_ReservationNew_TimeSlotId] ON [ReservationNew] ([TimeSlotId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_TimeSlot_IsActive] ON [TimeSlot] ([IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_TimeSlot_Restaurant_StartTime] ON [TimeSlot] ([RestaurantId], [StartTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_TimeSlot_RestaurantId] ON [TimeSlot] ([RestaurantId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    CREATE INDEX [IX_TimeSlot_StartTime] ON [TimeSlot] ([StartTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    ALTER TABLE [MemberLogins] ADD CONSTRAINT [FK_MemberLogins_Members_MemberID] FOREIGN KEY ([MemberID]) REFERENCES [Members] ([MemberID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717030505_AddReservationSystem'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250717030505_AddReservationSystem', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717062727_AddCapacityToRestaurant'
)
BEGIN
    ALTER TABLE [Restaurants] ADD [Capacity] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717062727_AddCapacityToRestaurant'
)
BEGIN
    CREATE TABLE [RestaurantManager] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [RestaurantId] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_RestaurantManager] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RestaurantManager_Members_UserId] FOREIGN KEY ([UserId]) REFERENCES [Members] ([MemberID]) ON DELETE CASCADE,
        CONSTRAINT [FK_RestaurantManager_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([RestaurantID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717062727_AddCapacityToRestaurant'
)
BEGIN
    CREATE INDEX [IX_RestaurantManager_RestaurantId] ON [RestaurantManager] ([RestaurantId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717062727_AddCapacityToRestaurant'
)
BEGIN
    CREATE INDEX [IX_RestaurantManager_UserId] ON [RestaurantManager] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250717062727_AddCapacityToRestaurant'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250717062727_AddCapacityToRestaurant', N'8.0.16');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[VerificationCode]') AND [c].[name] = N'ExpireDate');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [VerificationCode] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [VerificationCode] ADD DEFAULT ((dateadd(minute,5,sysutcdatetime()))) FOR [ExpireDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[VerificationCode]') AND [c].[name] = N'CreatedDate');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [VerificationCode] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [VerificationCode] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SystemLog]') AND [c].[name] = N'CreatedAt');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [SystemLog] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [SystemLog] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Roles]') AND [c].[name] = N'UpdatedDate');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Roles] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [Roles] ADD DEFAULT ((sysutcdatetime())) FOR [UpdatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Roles]') AND [c].[name] = N'CreatedDate');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Roles] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [Roles] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RestaurantStaff]') AND [c].[name] = N'JoinedDate');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [RestaurantStaff] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [RestaurantStaff] ADD DEFAULT ((sysutcdatetime())) FOR [JoinedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RestaurantManagerApplication]') AND [c].[name] = N'SubmittedAt');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [RestaurantManagerApplication] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [RestaurantManagerApplication] ADD DEFAULT ((sysutcdatetime())) FOR [SubmittedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reservation]') AND [c].[name] = N'CreatedDate');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Reservation] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [Reservation] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Report]') AND [c].[name] = N'ReportDate');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Report] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [Report] ADD DEFAULT ((sysutcdatetime())) FOR [ReportDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentLog]') AND [c].[name] = N'CreatedDate');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [PaymentLog] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [PaymentLog] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var13 sysname;
    SELECT @var13 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'UpdatedAt');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var13 + '];');
    ALTER TABLE [Orders] ADD DEFAULT ((sysutcdatetime())) FOR [UpdatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var14 sysname;
    SELECT @var14 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'OrderTime');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var14 + '];');
    ALTER TABLE [Orders] ADD DEFAULT ((sysutcdatetime())) FOR [OrderTime];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var15 sysname;
    SELECT @var15 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'CreatedAt');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var15 + '];');
    ALTER TABLE [Orders] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var16 sysname;
    SELECT @var16 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Notifications]') AND [c].[name] = N'CreatedDate');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Notifications] DROP CONSTRAINT [' + @var16 + '];');
    ALTER TABLE [Notifications] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var17 sysname;
    SELECT @var17 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Menu]') AND [c].[name] = N'UpdatedAt');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Menu] DROP CONSTRAINT [' + @var17 + '];');
    ALTER TABLE [Menu] ADD DEFAULT ((sysutcdatetime())) FOR [UpdatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var18 sysname;
    SELECT @var18 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Menu]') AND [c].[name] = N'CreatedAt');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [Menu] DROP CONSTRAINT [' + @var18 + '];');
    ALTER TABLE [Menu] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var19 sysname;
    SELECT @var19 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Members]') AND [c].[name] = N'RegisterDate');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [Members] DROP CONSTRAINT [' + @var19 + '];');
    ALTER TABLE [Members] ADD DEFAULT ((sysutcdatetime())) FOR [RegisterDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var20 sysname;
    SELECT @var20 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberRoles]') AND [c].[name] = N'UpdatedDate');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [MemberRoles] DROP CONSTRAINT [' + @var20 + '];');
    ALTER TABLE [MemberRoles] ADD DEFAULT ((sysutcdatetime())) FOR [UpdatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var21 sysname;
    SELECT @var21 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberRoles]') AND [c].[name] = N'EffectiveDate');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [MemberRoles] DROP CONSTRAINT [' + @var21 + '];');
    ALTER TABLE [MemberRoles] ADD DEFAULT ((sysutcdatetime())) FOR [EffectiveDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var22 sysname;
    SELECT @var22 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberRoles]') AND [c].[name] = N'CreatedDate');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [MemberRoles] DROP CONSTRAINT [' + @var22 + '];');
    ALTER TABLE [MemberRoles] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var23 sysname;
    SELECT @var23 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberPointLog]') AND [c].[name] = N'CreatedDate');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [MemberPointLog] DROP CONSTRAINT [' + @var23 + '];');
    ALTER TABLE [MemberPointLog] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var24 sysname;
    SELECT @var24 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberLogins]') AND [c].[name] = N'BindDate');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [MemberLogins] DROP CONSTRAINT [' + @var24 + '];');
    ALTER TABLE [MemberLogins] ADD DEFAULT ((sysutcdatetime())) FOR [BindDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var25 sysname;
    SELECT @var25 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberBlacklist]') AND [c].[name] = N'BannedDate');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [MemberBlacklist] DROP CONSTRAINT [' + @var25 + '];');
    ALTER TABLE [MemberBlacklist] ADD DEFAULT ((sysutcdatetime())) FOR [BannedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var26 sysname;
    SELECT @var26 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberAppeal]') AND [c].[name] = N'CreatedDate');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [MemberAppeal] DROP CONSTRAINT [' + @var26 + '];');
    ALTER TABLE [MemberAppeal] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var27 sysname;
    SELECT @var27 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberActionLog]') AND [c].[name] = N'CreatedDate');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [MemberActionLog] DROP CONSTRAINT [' + @var27 + '];');
    ALTER TABLE [MemberActionLog] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var28 sysname;
    SELECT @var28 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ItemOptionGroup]') AND [c].[name] = N'UpdatedAt');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [ItemOptionGroup] DROP CONSTRAINT [' + @var28 + '];');
    ALTER TABLE [ItemOptionGroup] ADD DEFAULT ((sysutcdatetime())) FOR [UpdatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var29 sysname;
    SELECT @var29 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ItemOptionGroup]') AND [c].[name] = N'CreatedAt');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [ItemOptionGroup] DROP CONSTRAINT [' + @var29 + '];');
    ALTER TABLE [ItemOptionGroup] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var30 sysname;
    SELECT @var30 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ItemOption]') AND [c].[name] = N'UpdatedAt');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [ItemOption] DROP CONSTRAINT [' + @var30 + '];');
    ALTER TABLE [ItemOption] ADD DEFAULT ((sysutcdatetime())) FOR [UpdatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var31 sysname;
    SELECT @var31 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ItemOption]') AND [c].[name] = N'CreatedAt');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [ItemOption] DROP CONSTRAINT [' + @var31 + '];');
    ALTER TABLE [ItemOption] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedAt];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var32 sysname;
    SELECT @var32 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CommentSaves]') AND [c].[name] = N'SavedDate');
    IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [CommentSaves] DROP CONSTRAINT [' + @var32 + '];');
    ALTER TABLE [CommentSaves] ADD DEFAULT ((sysutcdatetime())) FOR [SavedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var33 sysname;
    SELECT @var33 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CommentPhotos]') AND [c].[name] = N'UploadDate');
    IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [CommentPhotos] DROP CONSTRAINT [' + @var33 + '];');
    ALTER TABLE [CommentPhotos] ADD DEFAULT ((sysutcdatetime())) FOR [UploadDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var34 sysname;
    SELECT @var34 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CommentLikes]') AND [c].[name] = N'LikedDate');
    IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [CommentLikes] DROP CONSTRAINT [' + @var34 + '];');
    ALTER TABLE [CommentLikes] ADD DEFAULT ((sysutcdatetime())) FOR [LikedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var35 sysname;
    SELECT @var35 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Comment]') AND [c].[name] = N'CommentDate');
    IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [Comment] DROP CONSTRAINT [' + @var35 + '];');
    ALTER TABLE [Comment] ADD DEFAULT ((sysutcdatetime())) FOR [CommentDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var36 sysname;
    SELECT @var36 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AvailableDateTimeSlot]') AND [c].[name] = N'CreatedDate');
    IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [AvailableDateTimeSlot] DROP CONSTRAINT [' + @var36 + '];');
    ALTER TABLE [AvailableDateTimeSlot] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var37 sysname;
    SELECT @var37 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AutoGenerateTime]') AND [c].[name] = N'CreatedDate');
    IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [AutoGenerateTime] DROP CONSTRAINT [' + @var37 + '];');
    ALTER TABLE [AutoGenerateTime] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    DECLARE @var38 sysname;
    SELECT @var38 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AdvancePayment]') AND [c].[name] = N'CreatedDate');
    IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [AdvancePayment] DROP CONSTRAINT [' + @var38 + '];');
    ALTER TABLE [AdvancePayment] ADD DEFAULT ((sysutcdatetime())) FOR [CreatedDate];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250718080403_UtcTimeChange'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250718080403_UtcTimeChange', N'8.0.16');
END;
GO

COMMIT;
GO

