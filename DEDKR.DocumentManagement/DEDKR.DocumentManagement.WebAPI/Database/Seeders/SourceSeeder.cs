using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Seedings
{
    public static class SourceSeeder
    {
        public static void Seed(EntityTypeBuilder<Source> builder)
        {
            builder.HasData(

                // ==========================================
                // 1. REGISTRATION AND INVENTORY AUTHORITIES
                // ==========================================

                // Excel: Document type 1, row 3
                CreateSource(
                    number: 1,
                    sourceCategoryUid:
                        SourceCategorySeeder.RegistrationCategoryUid,
                    name: "Texniki inventarlaşdırma və mülkiyyət hüquqlarının qeydiyyatı idarələri",
                    description:
                        "Qeydiyyat vəsiqələrinin və texniki pasportların verilməsi ilə əlaqəli tarixi qeydiyyat və inventarlaşdırma orqanları.",
                    activityPeriodNote:
                        "1990-cı illər – 2005/2006. " +
                        "Yaranma tarixi rəsmi mənbədə tapılmadı. " +
                        "Ayrı orqanların apardığı hüquq qeydiyyatı " +
                        "06.07.2006-dək hüquqi qüvvəsini saxlayır."
                ),

                // Excel: Document type 3, row 41
                CreateSource(
                    number: 2,
                    sourceCategoryUid:
                        SourceCategorySeeder.RegistrationCategoryUid,
                    name: "Dövlət Torpaq və Xəritəçəkmə Komitəsi",
                    abbreviation: "DTXK",
                    description:
                        "Torpaq kadastrı, yerquruluşu, torpaqların monitorinqi, geodeziya və xəritəçəkmə sahəsində fəaliyyət göstərmiş dövlət orqanı.",
                    activityStartDate: new DateTime(2001, 4, 18),
                    activityEndDate: new DateTime(2015, 2, 5),
                    activityPeriodNote:
                        "18.04.2001 tarixli 460 nömrəli Fərmanla yaradılıb. " +
                        "05.02.2015 tarixli 453 nömrəli Fərmanla ləğv edilib."
                ),

                // Excel: Document types 5, 6
                CreateSource(
                    number: 3,
                    sourceCategoryUid:
                        SourceCategorySeeder.RegistrationCategoryUid,
                    name: "Qeydiyyat orqanı",
                    description:
                        "Daşınmaz əmlakın dövlət reyestrindən çıxarışların və qabaqcadan qeydiyyat barədə arayışların verilməsi ilə əlaqəli ümumi mənbə."
                ),

                // Excel: Document type 14, row 259
                CreateSource(
                    number: 4,
                    sourceCategoryUid:
                        SourceCategorySeeder.RegistrationCategoryUid,
                    name: "Keçmiş Kommunal Təsərrüfatı Nazirliyi",
                    description:
                        "Evlərin inventarizasiya və qiymətləndirmə pasportlarının mənbəyi kimi göstərilən keçmiş dövlət qurumu.",
                    activityPeriodNote:
                        "1946 – 1993 (Mayda komitəyə çevrilib)."
                ),

                // Excel: Document type 15, row 269
                CreateSource(
                    number: 8,
                    sourceCategoryUid:
                        SourceCategorySeeder.RegistrationCategoryUid,
                    name: "Texniki inventarlaşdırma büroları",
                    shortName: "TI büroları",
                    description:
                        "Texniki inventarlaşdırma və torpaq qeydlərinin aparılması ilə əlaqəli tarixi bürolar.",
                    activityPeriodNote:
                        "1920/1921 – 1991."
                ),

                // ==========================================
                // 2. LOCAL AUTHORITIES AND SOVIETS
                // ==========================================

                // Excel: Document type 2, row 22
                CreateSource(
                    number: 5,
                    sourceCategoryUid:
                        SourceCategorySeeder.LocalAuthorityCategoryUid,
                    name: "Keçmiş xalq deputatları sovetləri",
                    description:
                        "Torpaq sahələrinə dövlət aktlarının və müvəqqəti istifadə şəhadətnamələrinin mənbəyi kimi göstərilən tarixi yerli idarəetmə orqanları.",
                    activityPeriodNote:
                        "1920–1991 (formal olaraq 1995-ci il Konstitusiyasınadək)."
                ),

                // Excel: Document type 7, row 126
                CreateSource(
                    number: 6,
                    sourceCategoryUid:
                        SourceCategorySeeder.LocalAuthorityCategoryUid,
                    name: "Yerli icra hakimiyyəti bağ təsərrüfatı idarələri",
                    description:
                        "Bağ sahələrinə dair icarə müqavilələrinin, sərəncamların və orderlərin verilməsi ilə əlaqəli idarələr.",
                    activityEndDate: new DateTime(2007, 5, 22),
                    activityPeriodNote:
                        "1949 – 22.05.2007 (ləğv)."
                ),

                // Excel: Document type 15, row 269
                CreateSource(
                    number: 7,
                    sourceCategoryUid:
                        SourceCategorySeeder.LocalAuthorityCategoryUid,
                    name: "Yerli sovetlərin təsərrüfat şöbələri",
                    description:
                        "Torpaq qeydlərinin aparılması ilə əlaqəli keçmiş yerli sovetlərin təsərrüfat şöbələri.",
                    activityPeriodNote:
                        "1920/1921 – 1991."
                ),

                // Excel: Document type 16, row 279
                CreateSource(
                    number: 9,
                    sourceCategoryUid:
                        SourceCategorySeeder.LocalAuthorityCategoryUid,
                    name: "Zəhmətkeş və xalq deputatları sovetləri",
                    description:
                        "Torpaq ayrılması və mənzillərin mülkiyyətə verilməsi barədə qərarların mənbəyi kimi göstərilən tarixi idarəetmə orqanları.",
                    activityPeriodNote:
                        "1921 – 1991."
                ),

                // Excel: Document types 17, 19, 26, 31, 32
                CreateSource(
                    number: 10,
                    sourceCategoryUid:
                        SourceCategorySeeder.LocalAuthorityCategoryUid,
                    name: "Yerli orqanlar",
                    description:
                        "Təsərrüfat və torpaq kitablarından çıxarışların, tikinti sənədlərinin, yaşayış sahələrinin təyinatının dəyişdirilməsi və yenidənqurma sənədlərinin ümumi mənbəyi."
                ),

                // Excel: Document type 20, row 346
                CreateSource(
                    number: 11,
                    sourceCategoryUid:
                        SourceCategorySeeder.LocalAuthorityCategoryUid,
                    name: "Yerli icra hakimiyyəti nümayəndələri",
                    description:
                        "Yaşayış evinin tikintisi üçün torpaq ayrılması barədə qərarların verilməsi ilə əlaqəli mənbə.",
                    activityPeriodNote:
                        "1991 – hazırda."
                ),

                // Excel: Document types 21, 25
                CreateSource(
                    number: 12,
                    sourceCategoryUid:
                        SourceCategorySeeder.LocalAuthorityCategoryUid,
                    name: "Yerli icra hakimiyyəti orqanları",
                    description:
                        "Fərdi yaşayış evlərinin inşası, torpaq sahələrinin istifadəyə və icarəyə verilməsi ilə əlaqəli yerli icra hakimiyyəti orqanları.",
                    activityPeriodNote:
                        "1991 – hazırda."
                ),

                // Excel: Document type 22, row 375
                CreateSource(
                    number: 13,
                    sourceCategoryUid:
                        SourceCategorySeeder.LocalAuthorityCategoryUid,
                    name: "Müvafiq icra hakimiyyəti orqanı",
                    description:
                        "Mənzil fonduna aid yaşayış sahələrinin verilməsi barədə orderlərin, sərəncamların və kirayə müqavilələrinin ümumi mənbəyi."
                ),

                // ==========================================
                // 3. STATE PROPERTY AUTHORITIES
                // ==========================================

                // Excel: Document type 4, row 87
                CreateSource(
                    number: 14,
                    sourceCategoryUid:
                        SourceCategorySeeder.StatePropertyCategoryUid,
                    name: "Dövlət əmlakını idarə edən və özəlləşdirən qurum",
                    description:
                        "Özəlləşdirilən müəssisə və obyektlərə dair mülkiyyət və torpaq satışı şəhadətnamələrinin ümumi mənbəyi."
                ),

                // Excel: Document type 11, row 220
                CreateSource(
                    number: 15,
                    sourceCategoryUid:
                        SourceCategorySeeder.StatePropertyCategoryUid,
                    name: "Dövlət əmlak qurumu",
                    description:
                        "Daşınmaz dövlət əmlakının alqı-satqı və icarə müqavilələrinin ümumi mənbəyi."
                ),

                // Excel: Document type 12, row 239
                CreateSource(
                    number: 16,
                    sourceCategoryUid:
                        SourceCategorySeeder.StatePropertyCategoryUid,
                    name: "Hərrac təşkilatçısı",
                    description:
                        "Hərracın nəticələri haqqında protokolların mənbəyi. Excel-də Hərracların Təşkili Mərkəzi PHŞ qeyd olunur.",
                    activityPeriodNote:
                        "26.06.2021 – hazırda " +
                        "(\"Hərracların Təşkili Mərkəzi\" PHŞ). " +
                        "Göstərilən tarix konkret mərkəzə aiddir."
                ),

                // ==========================================
                // 4. NOTARIES, BANKS AND COURTS
                // ==========================================

                // Excel: Document type 10, row 201
                CreateSource(
                    number: 17,
                    sourceCategoryUid:
                        SourceCategorySeeder.LegalCategoryUid,
                    name: "Notariuslar",
                    description:
                        "Notariat qaydasında təsdiqlənən müqavilələrin, vərəsəlik və mülkiyyət şəhadətnamələrinin və digər notariat sənədlərinin mənbəyi.",
                    activityPeriodNote:
                        "1814 – hazırda (Excel-də göstərilən tarixi dövr)."
                ),

                // Excel: Document type 13, row 249
                CreateSource(
                    number: 18,
                    sourceCategoryUid:
                        SourceCategorySeeder.LegalCategoryUid,
                    name: "İpoteka tərəfləri",
                    description:
                        "İpoteka hüququnu təsbit edən ipoteka kağızı ilə əlaqəli tərəflər. Konkret dövlət qurumu deyil."
                ),

                // Excel: Document type 24, row 413
                CreateSource(
                    number: 19,
                    sourceCategoryUid:
                        SourceCategorySeeder.LegalCategoryUid,
                    name: "Məhkəmələr",
                    description:
                        "Daşınmaz əmlakla bağlı məhkəmə bildirişlərinin və məhkəmə aktlarının mənbəyi.",
                    activityPeriodNote:
                        "1918/1920 – hazırda."
                ),

                // ==========================================
                // 5. AGRICULTURAL AUTHORITIES
                // ==========================================

                // Excel: Document type 8, row 154
                CreateSource(
                    number: 20,
                    sourceCategoryUid:
                        SourceCategorySeeder.AgriculturalCategoryUid,
                    name: "Kollektiv bağçılıq-yoldaşlıq təsərrüfatı",
                    description:
                        "Üzvlük kitabçalarının, iclas protokollarından çıxarışların və üzvlərin siyahılarının mənbəyi.",
                    activityPeriodNote:
                        "1949 – 22.05.2007 " +
                        "(bu tarixdən sonra verilən sənədlər hüquq qeydiyyatı üçün əsas sayılmır). " +
                        "Bu tarix qurumun ləğv tarixi kimi qəbul edilmir."
                ),

                // Excel: Document type 9, row 182
                CreateSource(
                    number: 21,
                    sourceCategoryUid:
                        SourceCategorySeeder.AgriculturalCategoryUid,
                    name: "Rayon aqrar islahat komissiyaları",
                    description:
                        "Aqrar islahat komissiyalarının qərarlarının və torpaq payı alan şəxslərin siyahılarının mənbəyi.",
                    activityPeriodNote:
                        "1995 – 2001 (Dövlət Aqrar İslahat Komissiyası formal olaraq 20.04.2005-dək)."
                ),

                // Excel: Document type 18, row 317
                CreateSource(
                    number: 22,
                    sourceCategoryUid:
                        SourceCategorySeeder.AgriculturalCategoryUid,
                    name: "Kolxozlar",
                    description:
                        "Həyətyanı torpaq sahələrinin verilməsi barədə qərarların mənbəyi kimi göstərilən kollektiv kənd təsərrüfatı müəssisələri.",
                    activityPeriodNote:
                        "1920 – 1995 (islahat 1995-ci ildən başlayıb, əsasən 2000-ci illərin əvvəlinədək başa çatıb)."
                ),

                // Excel: Document type 18, row 317
                CreateSource(
                    number: 23,
                    sourceCategoryUid:
                        SourceCategorySeeder.AgriculturalCategoryUid,
                    name: "Sovxozlar",
                    description:
                        "Həyətyanı torpaq sahələrinin verilməsi barədə qərarların və əmrlərin mənbəyi kimi göstərilən dövlət kənd təsərrüfatı təsərrüfatları.",
                    activityPeriodNote:
                        "1920 – 1995 (islahat 1995-ci ildən başlayıb, əsasən 2000-ci illərin əvvəlinədək başa çatıb)."
                ),

                // Excel: Document type 18, row 317
                CreateSource(
                    number: 24,
                    sourceCategoryUid:
                        SourceCategorySeeder.AgriculturalCategoryUid,
                    name: "Dövlət kənd təsərrüfatı müəssisələri",
                    description:
                        "Həyətyanı torpaq sahələrinin verilməsi barədə qərarların və əmrlərin mənbəyi kimi göstərilən dövlət müəssisələri.",
                    activityPeriodNote:
                        "1920 – 1995 (islahat 1995-ci ildən başlayıb, əsasən 2000-ci illərin əvvəlinədək başa çatıb)."
                ),

                // Excel: Document type 28, row 534
                CreateSource(
                    number: 25,
                    sourceCategoryUid:
                        SourceCategorySeeder.AgriculturalCategoryUid,
                    name: "Prezidentin İşlər İdarəsi kənd təsərrüfatı müəssisəsi",
                    description:
                        "Torpaq ayrılmasına dair əmrlərin, arxiv arayışlarının və sxemlərin mənbəyi kimi göstərilən kənd təsərrüfatı müəssisəsi.",
                    activityPeriodNote:
                        "1991/1992 – 2022 (ləğv)."
                ),

                // ==========================================
                // 6. URBAN PLANNING AND CONSTRUCTION
                // ==========================================

                // Excel: Document type 23, row 403
                CreateSource(
                    number: 26,
                    sourceCategoryUid:
                        SourceCategorySeeder.UrbanPlanningCategoryUid,
                    name: "Mənzil-tikinti kooperativi",
                    abbreviation: "MTK",
                    description:
                        "MTK binalarında yaşayış və qeyri-yaşayış sahələrinin verilməsi barədə ümumi yığıncaq qərarlarının mənbəyi.",
                    activityPeriodNote:
                        "1920-ci illər – 1991 (Azərbaycan SSR dövrünün MTK-ları). " +
                        "Hüquqi varisləri bu gün də mövcud ola bilər."
                ),

                // Excel: Document type 26, row 469
                CreateSource(
                    number: 27,
                    sourceCategoryUid:
                        SourceCategorySeeder.UrbanPlanningCategoryUid,
                    name: "Dövlət Şəhərsalma və Arxitektura Komitəsi",
                    description:
                        "Şəhərsalma, tikintiyə və istismara icazə sənədləri, layihələr, baş və müfəssəl planlarla əlaqəli dövlət orqanı.",
                    activityStartDate: new DateTime(2006, 2, 28),
                    activityPeriodNote:
                        "28.02.2006 – hazırda."
                ),

                // Excel: Document type 27, row 515
                CreateSource(
                    number: 28,
                    sourceCategoryUid:
                        SourceCategorySeeder.UrbanPlanningCategoryUid,
                    name: "Mənzil İnşaatı Dövlət Agentliyi",
                    abbreviation: "MİDA",
                    description:
                        "MİDA-nın sərəncamına verilmiş torpaq sahələrində tikinti və istismar icazələri ilə əlaqəli dövlət qurumu.",
                    activityStartDate: new DateTime(2016, 4, 11),
                    activityPeriodNote:
                        "11.04.2016 tarixli 858 nömrəli Fərmanla yaradılıb. " +
                        "Excel-də hazırda fəaliyyət göstərdiyi qeyd olunur."
                ),

                // ==========================================
                // 7. OTHER RELEVANT AUTHORITIES
                // ==========================================

                // Excel: Document types 29, 30
                CreateSource(
                    number: 29,
                    sourceCategoryUid:
                        SourceCategorySeeder.OtherCategoryUid,
                    name: "Aidiyyəti qurumlar",
                    description:
                        "İşğaldan azad edilmiş ərazilərdə torpaq istifadəsi və icarəsi, habelə fəlakət və qəza nəticəsində dövlət vəsaiti hesabına tikilən evlərə dair sənədlərin ümumi mənbəyi."
                ),

                // Excel: Document type 31, row 609
                CreateSource(
                    number: 30,
                    sourceCategoryUid:
                        SourceCategorySeeder.OtherCategoryUid,
                    name: "İçərişəhər qoruğu",
                    description:
                        "İçərişəhər ərazisində yaşayış və qeyri-yaşayış sahələrinin təyinatının dəyişdirilməsi ilə əlaqəli mənbə.",
                    activityPeriodNote:
                        "10.08.1977 – hazırda. " +
                        "Excel-də qoruğa aid göstərilən tarixi dövr; " +
                        "konkret idarəetmə qurumunun yaranma tarixi ayrıca müəyyən edilməlidir."
                ),

                // Excel: Document type 31, row 609
                CreateSource(
                    number: 31,
                    sourceCategoryUid:
                        SourceCategorySeeder.OtherCategoryUid,
                    name: "Qala qoruğu",
                    description:
                        "Qala qoruğunun ərazisində yaşayış və qeyri-yaşayış sahələrinin təyinatının dəyişdirilməsi ilə əlaqəli mənbə.",
                    activityPeriodNote:
                        "18.04.1988 – hazırda. " +
                        "Excel-də qoruğa aid göstərilən tarixi dövr; " +
                        "konkret idarəetmə qurumunun yaranma tarixi ayrıca müəyyən edilməlidir."
                ),

                // Excel: Document type 32, row 646
                CreateSource(
                    number: 32,
                    sourceCategoryUid:
                        SourceCategorySeeder.OtherCategoryUid,
                    name: "Aidiyyəti qoruqlar",
                    description:
                        "Yenidənqurma və yenidən planlaşdırma qərarlarının, layihələrin və qəbul aktlarının ümumi mənbəyi kimi göstərilən qoruqlar."
                )
            );
        }

        private static Source CreateSource(
            int number,
            Guid sourceCategoryUid,
            string name,
            string? shortName = null,
            string? abbreviation = null,
            string? description = null,
            DateTime? activityStartDate = null,
            DateTime? activityEndDate = null,
            string? activityPeriodNote = null)
        {
            return new Source
            {
                Uid = Guid.Parse(
                    $"20000000-0000-0000-0000-{number:D12}"),

                // Foreign key
                SourceCategoryUid = sourceCategoryUid,

                // General information
                Name = name,
                ShortName = shortName,
                Abbreviation = abbreviation,
                Description = description,

                // Activity period
                ActivityStartDate = activityStartDate,
                ActivityEndDate = activityEndDate,
                ActivityPeriodNote = activityPeriodNote,

                // Audit information
                CreatedBy = null,
                CreatedAt = SourceCategorySeeder.SeedCreatedAt,
                UpdatedBy = null,
                UpdatedAt = null,

                // Soft delete information
                DeletedBy = null,
                DeletedAt = null,
                IsDeleted = false
            };
        }
    }
}