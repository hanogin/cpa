namespace EmergencyOutSystem.API.Enum
{
    public enum FileScanStatusResult
    {
        Scaning = 50,
        Success = 0
    }

    public enum FileScanStatus
    {
        Scaning = 50,
        Complete = 100, // It's not for clean or virus, just complete
    }

    public enum TaskStatusEnum
    {
        Close = 0,
        Active = 1,
        Archive = 3
    }

    public enum UserStatus
    {
        Active = 1,
        InActive = 0,
    }

    public enum UserRole
    {
        Admin = 1,
        Employy = 2,
    }


    public enum CommentType
    {
        General = 1,
        Pays = 2,
        KupatGemel = 3,
        ForClient = 4
    }
}
