namespace Domain.Enums
{
    public enum State
    {
        NotDeleted,
        Deleted
    }
    public enum TaskOrgType
    {
        studies = 1,
        Cases = 2,
        Classifications = 3,
        TechnicalOffice = 4,

    }
    public enum TeamMemberType
    {
        TechnicalOffice = 7,          // المكتب الفني
        SecretaryTechnicalOffice = 9, // سكرتير المكتب الفني
        LegalSupervisor = 10,        // المشرف
        LegalStudy = 11,       // الدارس 
        Legalparticipant = 12,   //   المشارك
        LegalCertified = 13,     //    المعتمد
        LegalRepresntor = 14,    // الممثل
        LegalSecretary = 15     // السكرتير
    }
    public enum DefaultUserType
    {
        Study = 1,
        Shared = 2,
        ArchivedDocument = 3,
        PreviousStudy = 4,
        Legal = 5,

    }
    public enum TaskAttachmentType
    {
        normal = 0,
        Transaction = 1,
        Completed = 2,
        FollowUp = 3

    }
    public enum TransactionRelatedStatus
    {
        Draft = 1,
        Running = 2,
        Inprogress = 3,
        Finished = 4,
    }
    public enum taskStatus
    {
        Incoming = 1,        // وارد
        InProgress = 2,      // قيد التنفيذ
        UnderReview = 3,     // قيد المراجعة
        Returned = 4, // معادة
        Archived = 5,  //مؤرشفه
        Draft = 6
    }

    public enum AddType
    {
        Save = 1,
        Refer = 2,
    }
    public enum UrlType
    {
        Task = 0,
        Transaction = 1,

    }

    public enum AssignmentStatus
    {
        penning = 0,     // معلق
        InProgress = 1,   // قيد التنفيذ
        Completed = 2,    // منتهية
        Cancelled = 3,    // ملغية
        Replace = 4,
        // مستبدل
    }

    public enum HistoryAction
    {


        Passing = 0, // التمرير
        Returned = 1, // الرد
        Classification = 2,
        Archived = 3,
        DeleteStudy = 4,
        Post = 5, // الاضافة
        Put = 6,// تعديل
        DeleteMember = 7,
        EdithSecretLevel = 8,
        PullStudy = 9,
        Sended = 10,
        Completed = 11,
        Deleted = 12,// الحذف
        ReferralNote = 13,// ملاحظة احاله
    }
    public enum Reference
    {
        Study = 1,
        Task = 2,
        Case = 3,
        Completion = 4,
        FollowUp = 5,

    }
    public enum SettingStatus
    {

        Received, Delayed, Remainder, Escalation, Acccepted, Refused, Transormed,
        DelayingSolve, Solved, CloseRequest, ReOpenRequest, Added, Rejected, AttributionRequest,
        ReOrderRequest, AcceptDelegation, RejectDelegation, AddDelegation, AddProceedingMember, AddNote,
        AddNewCommite, AddNewApproval, AddRating, BackrestDone, Feasibility_study, Close_Project,
        AddPermission, EditPermission, CancelPermission, renewalPermission, AcceptAndNotPublished,
        AcceptPermission, RejectPermission, AcceptPermissionReminder, AcceptRequest, AddJudgementGround,
        Approvment, Studies, DoucmentArchive, Defenses, Shares, Tasks
    }
    public enum TaskFinishType
    {
        Finish = 1, // انهاء مهمة
        RequestForStudy = 2, // طلب دراسة

    }
    public enum NotificationFieldType
    {
        EventTime = 1,                    // [وقت_الحدث]
        EventDate = 2,                    // [تاريخ_الحدث]
        StudyId = 3,                      // [رقم_الدراسة]
        StudyType = 4,                    // [نوع_الدراسة]
        TransactionNumber = 5,            // [رقم_المعاملة]
        ConfidentialityLevel = 6,         // [درجة_السرية]
        ProcessingLevel = 7,              // [درجة_المعالجة]
        ReferralNote = 8,                 // [ملاحظة_الإحالة]
        ReferrerName = 9,                 // [اسم_الممرر]
        ReplyNotes = 10,                  // [ملاحظات_الرد]
        OfficeHeadNotes = 11,             // [ملاحظات_رئيس_المكتب]
        RequestedDaysCount = 12,          // [عدد_الأيام_المطلوبة]
        ExtensionReason = 13,             // [سبب_التمديد]
        PreviousMemberName = 14,          // [اسم_العضو_السابق]
        NewMemberName = 15,               // [اسم_العضو_الجديد]
        ApproverName = 16,                // [اسم_المعتمد]
        WithdrawnByName = 17,             // [اسم_منشئ_إجراء_السحب]
        ParticipationTarget = 18,         // [الجهة_أو_الشخص_المطلوب_مشاركته]
        ParticipationSubject = 19,        // [موضوع_المشاركة]
        RejectionReason = 20,             // [سبب_الرفض]
        ParticipationResult = 21,         // [نتيجة_المشاركة]
        DocumentName = 22,                // [اسم_المستند] - يُعاد استخدامه أيضاً لـ [اسم_الوثيقة]
        MemberWithEditedPermissions = 23, // [اسم_العضو_المعدلة_صلاحياته]
        NewPermissionsList = 24,          // [قائمة_الصلاحيات_الجديدة]
        OpinionApproverName = 25,         // [اسم_معتمد_الرأي]
        StudyDeletionReason = 26,         // [سبب_حذف_الدراسة]
        AddedMemberName = 27,             // [اسم_العضو_المضاف]
        AssignedRole = 28,                // [الدور_المسند_إليه]
        NoteMentionByName = 29,           // [اسم_العضو_المشير]
        NoteText = 30,                    // [نص_الملاحظة]
        AddedProjectName = 31,            // [اسم_المشروع_المضاف]
        ProjectTemplate = 32,             // [نموذج_المشروع]

        // --- الحقول الجديدة لباقي الكروت ---
        TaskId = 33,                      // [رقم_المهمة]
        TaskName = 34,                    // [اسم_المهمة]
        TaskCompletedByName = 35,         // [اسم_المكلف]
        TaskClosedByName = 36,            // [اسم_المنهي]
        TaskUnassignedFromName = 37,      // [اسم_الملغي_عنه]
        DocumentId = 38,                  // [رقم_الوثيقة]
        ShareId = 39,                     // [رقم_المشاركة]
        PleaId = 40,                      // [رقم_الدفع]
        PleaName = 41,                    // [اسم_الدفع]
        PrecedentId = 42,                 // [رقم_السند]
        PrecedentName = 43,               // [اسم_السند]
        MemberOnLeaveName = 44,           // [اسم_العضو]
        SubstituteName = 45,              // [اسم_البديل]
        LeaveStartDate = 46,              // [تاريخ_البدء]
        LeaveEndDate = 47,                // [تاريخ_الانتهاء]
    }
    public enum CardType
    {
        Studies = 1,          // [كارت_الدراسات]
        Shares = 2,           // [كارت_المشاركات]
        ArchiveDocument = 3,  // [كارت_الوثائق]
        Tasks = 4,            // [كارت_المهام]
        Pleas = 5,            // [كارت_الدفوع]
        Precedents = 6,       // [كارت_الأسانيد]
        Leaves = 7            // [كارت_الإجازات]
    }
    public enum ActionType
    {
        // كارت الدراسات
        IncomingStudy = 1,                     // دراسة واردة
        AddNewStudy = 2,                       // إضافة دراسة جديدة
        TransferStudy = 3,                     // تمرير الدراسة
        ReplyStudy = 4,                        // رد الدراسة
        CompleteStudy = 5,                     // استكمال الدراسة
        ApproveStudy = 6,                      // اعتماد الدراسة
        ApproveExternalStudyOpinion = 7,       // إعتماد الرأي (للدراسة الخارجية)
        TransactionFollowUp = 8,               // التعقيب على المعاملة
        ApprovedStudyNotice = 9,               // دراسة معتمدة

        // كارت المهام
        AddNewTask = 10,                       // إضافة مهمة جديدة
        ReturnTaskForEdit = 11,                // رد المهمة للتعديل
        CompleteAndForwardTask = 12,           // إنهاء وإحالة المهمة
        UnassignTask = 13,                     // إلغاء إسناد المهمة

        // كارت الوثائق
        ReturnDocumentForCorrection = 14,      // رد الوثيقة للتصحيح

        // كارت المشاركات
        NewShareRequest = 15,                  // طلب مشاركة جديد
        AcceptShareRequest = 16,               // قبول طلب المشاركة
        RejectShareRequest = 17,               // رفض طلب المشاركة
        ReminderToSubmitStatement = 18,        // تذكير بتقديم الإفادة
        SubmitStatementAndReply = 19,          // تقديم الإفادة والرد
        RequestStatementCompletion = 20,       // طلب استكمال الإفادة
        UpdateFinalResponseDeadline = 21,      // تحديث مهلة الرد النهائي
        ReactivateParticipation = 22,          // إعادة تفعيل المشاركة

        // كارت الدفوع القانونية
        NewPlea = 23,                          // دفع جديد
        ReturnPleaForEdit = 24,                // رد الدفع للتعديل
        RejectPlea = 25,                       // رفض الدفع

        // كارت الأسانيد
        NewPrecedent = 26,                     // سند جديد
        ReturnPrecedentForEdit = 27,           // رد السند للتعديل
        RejectPrecedent = 28,                  // رفض السند

        // كارت الإجازات
        RegisterMemberLeave = 29,              // إجازة مستخدم
        AssignedAsSubstitute = 30              // تم تعيينك كبديل
    }

}
