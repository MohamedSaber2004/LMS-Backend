namespace LMS.Domain.Enums
{
    public enum AdminPermission
    {
        UsersRead = 101,
        UsersAdd = 102,
        UsersUpdate = 103,
        UsersDelete = 104,

        PermissionsRead = 201,
        PermissionsUpdate = 203,

        CoursesRead = 301,
        CoursesAdd = 302,
        CoursesUpdate = 303,
        CoursesDelete = 304,

        HelpCenterRead = 401,
        HelpCenterAdd = 402,
        HelpCenterUpdate = 403,
        HelpCenterDelete = 404,

        OnboardingRead = 501,
        OnboardingAdd = 502,
        OnboardingUpdate = 503,
        OnboardingDelete = 504,

        PackagesRead = 601,
        PackagesUpdate = 603,

        PackageTiersRead = 701,
        PackageTiersAdd = 702,
        PackageTiersUpdate = 703,
        PackageTiersDelete = 704,

        SessionsRead = 801,
        SessionsUpdate = 803,

        TeachersRead = 901,
        TeachersUpdate = 903,

        InstructorApplicationsRead = 1001,
        InstructorApplicationsUpdate = 1003,

        InstructorPricingUpdate = 1103,

        InstructorAvailabilityRead = 1201,
        InstructorAvailabilityAdd = 1202,
        InstructorAvailabilityUpdate = 1203,
        InstructorAvailabilityDelete = 1204,

        CountriesRead = 1301,
        CountriesAdd = 1302,
        CountriesUpdate = 1303,
        CountriesDelete = 1304,

        FinancesRead = 1401,

        CategoriesRead = 1501,
        CategoriesAdd = 1502,
        CategoriesUpdate = 1503,
        CategoriesDelete = 1504,

        SubscriptionsRead = 1601,
        SubscriptionsAdd = 1602,
        SubscriptionsUpdate = 1603,
        SubscriptionsDelete = 1604,

        PoliciesUpdate = 1703,

        AppVersionsUpdate = 1803,

        InstructorBanUpdate = 1903,

        LearnerDevicesRead = 2001,
        LearnerDevicesUpdate = 2003,
        LearnerDevicesDelete = 2004,

        SupportTicketsRead = 2101,
        SupportTicketsUpdate = 2103,
        SupportTicketsAssign = 2105,

        SupportCategoriesRead = 2201,
        SupportCategoriesAdd = 2202,
        SupportCategoriesUpdate = 2203,
        SupportCategoriesDelete = 2204,

        BannersRead = 2301,
        BannersAdd = 2302,
        BannersUpdate = 2303,
        BannersDelete = 2304,

        CouponsRead = 2401,
        CouponsAdd = 2402,
        CouponsUpdate = 2403,
        CouponsDelete = 2404,

        NotificationsRead = 2501,
        NotificationsAdd = 2502,

        TrialPeriodsRead = 2601,
        TrialPeriodsAdd = 2602,
        TrialPeriodsUpdate = 2603,
        TrialPeriodsDelete = 2604,

        LandingPageAdd = 2702,
        LandingPageUpdate = 2703,
        LandingPageDelete = 2704,

        InvoicesRead = 2801,
        InvoicesAdd = 2802,
        InvoicesUpdate = 2803,
        InvoicesDelete = 2804
    }
}
