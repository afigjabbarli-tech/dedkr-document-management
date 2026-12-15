using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Seedings
{
    public static class SourceCategorySeeder
    {
        public static readonly Guid RegistrationCategoryUid =
            Guid.Parse("10000000-0000-0000-0000-000000000001");

        public static readonly Guid LocalAuthorityCategoryUid =
            Guid.Parse("10000000-0000-0000-0000-000000000002");

        public static readonly Guid StatePropertyCategoryUid =
            Guid.Parse("10000000-0000-0000-0000-000000000003");

        public static readonly Guid LegalCategoryUid =
            Guid.Parse("10000000-0000-0000-0000-000000000004");

        public static readonly Guid AgriculturalCategoryUid =
            Guid.Parse("10000000-0000-0000-0000-000000000005");

        public static readonly Guid UrbanPlanningCategoryUid =
            Guid.Parse("10000000-0000-0000-0000-000000000006");

        public static readonly Guid OtherCategoryUid =
            Guid.Parse("10000000-0000-0000-0000-000000000007");

        internal static readonly DateTime SeedCreatedAt =
            new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc);

        public static void Seed(
            EntityTypeBuilder<SourceCategory> builder)
        {
            builder.HasData(
                CreateCategory(
                    RegistrationCategoryUid,
                    "Qeydiyyat və inventarlaşdırma orqanları",
                    "Daşınmaz əmlakın dövlət qeydiyyatı, texniki inventarlaşdırılması, uçotu və torpaq kadastrı ilə əlaqəli mənbələr.",
                    1),

                CreateCategory(
                    LocalAuthorityCategoryUid,
                    "Yerli icra hakimiyyəti və sovetlər",
                    "Yerli idarəetmə, torpaq ayrılması, mənzil təminatı və yerli uçot sənədləri ilə əlaqəli mənbələr.",
                    2),

                CreateCategory(
                    StatePropertyCategoryUid,
                    "Dövlət əmlakı qurumları",
                    "Dövlət əmlakının idarə edilməsi, özəlləşdirilməsi, satışı, icarəsi və hərracların təşkili ilə əlaqəli mənbələr.",
                    3),

                CreateCategory(
                    LegalCategoryUid,
                    "Notariat, bank və məhkəmə",
                    "Notariat hərəkətləri, ipoteka münasibətləri və məhkəmə sənədləri ilə əlaqəli mənbələr.",
                    4),

                CreateCategory(
                    AgriculturalCategoryUid,
                    "Aqrar və kənd təsərrüfatı qurumları",
                    "Aqrar islahatlar, bağçılıq, kənd təsərrüfatı və torpaq bölgüsü ilə əlaqəli mənbələr.",
                    5),

                CreateCategory(
                    UrbanPlanningCategoryUid,
                    "Şəhərsalma və tikinti qurumları",
                    "Şəhərsalma, mənzil tikintisi, tikintiyə və istismara icazələrin verilməsi ilə əlaqəli mənbələr.",
                    6),

                CreateCategory(
                    OtherCategoryUid,
                    "Digər aidiyyəti qurumlar",
                    "Digər kateqoriyalara daxil edilməyən aidiyyəti qurumlar və qoruqlar.",
                    7)
            );
        }

        private static SourceCategory CreateCategory(
            Guid uid,
            string name,
            string description,
            int displayOrder)
        {
            return new SourceCategory
            {
                Uid = uid,
                ParentUid = null,

                Name = name,
                Description = description,
                DisplayOrder = displayOrder,

                CreatedBy = null,
                CreatedAt = SeedCreatedAt,
                UpdatedBy = null,
                UpdatedAt = null,

                DeletedBy = null,
                DeletedAt = null,
                IsDeleted = false
            };
        }
    }
}