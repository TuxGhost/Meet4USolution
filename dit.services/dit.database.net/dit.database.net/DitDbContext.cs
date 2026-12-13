using System;
using System.Collections.Generic;
using dit.database.net.Entitities;
using dit.database.net.Configurations;
using dit.database.net.Configurations.SqLite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
//using MySql.EntityFrameworkCore.Extensions;


namespace dit.database.net;

public partial class DitDbContext : DbContext
{
    public DitDbContext()
    {
    }

    public DitDbContext(DbContextOptions<DitDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Accounting> Accountings { get; set; } = null!;

    public virtual DbSet<Country> Countries { get; set; } = null!;

    public virtual DbSet<DitcmsInfo> DitcmsInfos { get; set; } = null!;
    public virtual DbSet<Event> Events { get; set; } = null!;

    public virtual DbSet<Favorite> Favorites { get; set; } = null!;

    public virtual DbSet<FormCcontact> FormCcontacts { get; set; } = null!;

    public virtual DbSet<FormContact> FormContacts { get; set; } = null!;

    public virtual DbSet<FormInfoTekstNieuwsflash> FormInfoTekstNieuwsflashes { get; set; } = null!;

    public virtual DbSet<FormTestForm> FormTestForms { get; set; } = null!;

    public virtual DbSet<Groupright> Grouprights { get; set; } = null!;

    public virtual DbSet<Groupright1> Grouprights1 { get; set; } = null!;

    public virtual DbSet<Iva> Ivas { get; set; } = null!;

    public virtual DbSet<IvaItem> IvaItems { get; set; } = null!;    

    public virtual DbSet<Language> Languages { get; set; } = null!;

    public virtual DbSet<LanguageSite> LanguageSites { get; set; } = null!;

    public virtual DbSet<Mailtemplate> Mailtemplates { get; set; } = null!;

    public virtual DbSet<MailtemplateTemplate> MailtemplateTemplates { get; set; } = null!;

    public virtual DbSet<ManualBarcode> ManualBarcodes { get; set; } = null!;

    public virtual DbSet<Manufacturer> Manufacturers { get; set; } = null!;

    public virtual DbSet<ModArticle> ModArticles { get; set; } = null!;

    public virtual DbSet<ModArticlesArticle> ModArticlesArticles { get; set; } = null!;

    public virtual DbSet<ModArticlesArticleRelated> ModArticlesArticleRelateds { get; set; } = null!;

    public virtual DbSet<ModArticlesArticleRevision> ModArticlesArticleRevisions { get; set; } = null!;

    public virtual DbSet<ModArticlesArticleToCategory> ModArticlesArticleToCategories { get; set; } = null!;

    public virtual DbSet<ModArticlesArticleToTag> ModArticlesArticleToTags { get; set; } = null!;

    public virtual DbSet<ModArticlesCategory> ModArticlesCategories { get; set; } = null!;

    public virtual DbSet<ModArticlesChangelog> ModArticlesChangelogs { get; set; } = null!;

    public virtual DbSet<ModArticlesComment> ModArticlesComments { get; set; } = null!;

    public virtual DbSet<ModArticlesTag> ModArticlesTags { get; set; } = null!;

    public virtual DbSet<ModArticlesVote> ModArticlesVotes { get; set; } = null!;

    public virtual DbSet<ModBanner> ModBanners { get; set; } = null!;    

    public virtual DbSet<ModBannerImage> ModBannerImages { get; set; } = null!;

    public virtual DbSet<ModBannerStat> ModBannerStats { get; set; } = null!;

    public virtual DbSet<ModClubAgegroup> ModClubAgegroups { get; set; } = null!;

    public virtual DbSet<ModClubConfig> ModClubConfigs { get; set; } = null!;

    public virtual DbSet<ModClubEvent> ModClubEvents { get; set; } = null!;

    public virtual DbSet<ModClubEventComment> ModClubEventComments { get; set; } = null!;

    public virtual DbSet<ModClubEventDate> ModClubEventDates { get; set; } = null!;

    public virtual DbSet<ModClubEventImage> ModClubEventImages { get; set; } = null!;

    public virtual DbSet<ModClubEventMembertype> ModClubEventMembertypes { get; set; } = null!;

    public virtual DbSet<ModClubEventOrganisator> ModClubEventOrganisators { get; set; } = null!;

    public virtual DbSet<ModClubNotification> ModClubNotifications { get; set; } = null!;

    public virtual DbSet<ModClubTag> ModClubTags { get; set; } = null!;

    public virtual DbSet<ModClubTransaction> ModClubTransactions { get; set; } = null!;

    public virtual DbSet<ModClubUser> ModClubUsers { get; set; } = null!;

    public virtual DbSet<ModClubUserAuth> ModClubUserAuths { get; set; } = null!;

    public virtual DbSet<ModClubUserBlacklist> ModClubUserBlacklists { get; set; } = null!;

    public virtual DbSet<ModClubUserEvent> ModClubUserEvents { get; set; } = null!;

    public virtual DbSet<ModClubUserOld> ModClubUserOlds { get; set; } = null!;

    public virtual DbSet<ModClubUserSubscription> ModClubUserSubscriptions { get; set; } = null!;

    public virtual DbSet<ModClubWallpost> ModClubWallposts { get; set; } = null!;

    public virtual DbSet<ModClubWallpostComment> ModClubWallpostComments { get; set; } = null!;

    public virtual DbSet<ModClubWallpostImage> ModClubWallpostImages { get; set; } = null!;

    public virtual DbSet<ModCommunityAddress> ModCommunityAddresses { get; set; } = null!;

    public virtual DbSet<ModCommunityGroup> ModCommunityGroups { get; set; } = null!;

    public virtual DbSet<ModCommunityMailtemplate> ModCommunityMailtemplates { get; set; } = null!;

    public virtual DbSet<ModCommunityModule> ModCommunityModules { get; set; } = null!;

    public virtual DbSet<ModCommunityModuleInstance> ModCommunityModuleInstances { get; set; } = null!;

    public virtual DbSet<ModCommunityRegister> ModCommunityRegisters { get; set; } = null!;

    public virtual DbSet<ModCommunitySignup> ModCommunitySignups { get; set; } = null!; 

    public virtual DbSet<ModCommunityTemplateModuleinstance> ModCommunityTemplateModuleinstances { get; set; } = null!;

    public virtual DbSet<ModCommunityUser> ModCommunityUsers { get; set; } = null!;

    public virtual DbSet<ModCommunityView> ModCommunityViews { get; set; } = null!;

    public virtual DbSet<ModForm> ModForms { get; set; } = null!;

    public virtual DbSet<ModFormChoice> ModFormChoices { get; set; } = null!;

    public virtual DbSet<ModFormField> ModFormFields { get; set; } = null!;

    public virtual DbSet<ModForum> ModForums { get; set; } = null!;

    public virtual DbSet<ModForumCategory> ModForumCategories { get; set; } = null!;

    public virtual DbSet<ModForumForum> ModForumForums { get; set; } = null!;

    public virtual DbSet<ModForumPost> ModForumPosts { get; set; } = null!;

    public virtual DbSet<ModForumUser> ModForumUsers { get; set; } = null!;

    public virtual DbSet<ModLink> ModLinks { get; set; } = null!;

    public virtual DbSet<ModLinksLink> ModLinksLinks { get; set; } = null!;

    public virtual DbSet<ModMailinglist> ModMailinglists { get; set; } = null!;

    public virtual DbSet<ModMailinglistArchive> ModMailinglistArchives { get; set; } = null!;

    public virtual DbSet<ModMailinglistBlockType> ModMailinglistBlockTypes { get; set; } = null!;

    public virtual DbSet<ModMailinglistEasyblock> ModMailinglistEasyblocks { get; set; } = null!;

    public virtual DbSet<ModMailinglistEasyimg> ModMailinglistEasyimgs { get; set; } = null!;

    public virtual DbSet<ModMailinglistEasymail> ModMailinglistEasymails { get; set; } = null!;

    public virtual DbSet<ModMailinglistMailOption> ModMailinglistMailOptions { get; set; } = null!;

    public virtual DbSet<ModMailinglistProfile> ModMailinglistProfiles { get; set; } = null!;

    public virtual DbSet<ModMailinglistProfilesSubscription> ModMailinglistProfilesSubscriptions { get; set; } = null!;

    public virtual DbSet<ModMailinglistProfilingSubscription> ModMailinglistProfilingSubscriptions { get; set; } = null!;

    public virtual DbSet<ModMailinglistSaved> ModMailinglistSaveds { get; set; } = null!;

    public virtual DbSet<ModMailinglistServer> ModMailinglistServers { get; set; } = null!;

    public virtual DbSet<ModMailinglistSubscription> ModMailinglistSubscriptions { get; set; } = null!;

    public virtual DbSet<ModMailinglistSubscription2> ModMailinglistSubscription2s { get; set; } = null!;

    public virtual DbSet<ModMailinglistTemplate> ModMailinglistTemplates { get; set; } = null!;

    public virtual DbSet<ModPoll> ModPolls { get; set; } = null!;

    public virtual DbSet<ModPollClubVoter> ModPollClubVoters { get; set; } = null!;

    public virtual DbSet<ModPollOption> ModPollOptions { get; set; } = null!;

    public virtual DbSet<ModPollTranslation> ModPollTranslations { get; set; } = null!;

    public virtual DbSet<ModPollVoter> ModPollVoters { get; set; } = null!;

    public virtual DbSet<ModSimpleimage> ModSimpleimages { get; set; } = null!;

    public virtual DbSet<ModSimpleimageImage> ModSimpleimageImages { get; set; } = null!;

    public virtual DbSet<ModSocialModuleinstance> ModSocialModuleinstances { get; set; } = null!;

    public virtual DbSet<ModTweet> ModTweets { get; set; } = null!;

    public virtual DbSet<Module> Modules { get; set; } = null!;

    public virtual DbSet<Moduleinstance> Moduleinstances { get; set; } = null!;

    public virtual DbSet<Moduleright> Modulerights { get; set; } = null!;

    public virtual DbSet<Owner> Owners { get; set; } = null!;

    public virtual DbSet<Page> Pages { get; set; } = null!;

    public virtual DbSet<PageLanguage> PageLanguages { get; set; } = null!;

    public virtual DbSet<PageModuleinstance> PageModuleinstances { get; set; } = null!;

    public virtual DbSet<Pageview> Pageviews { get; set; } = null!;

    public virtual DbSet<Searchtable> Searchtables { get; set; } = null!;

    public virtual DbSet<Security> Securities { get; set; } = null!;

    public virtual DbSet<SecurityIp> SecurityIps { get; set; } = null!;

    public virtual DbSet<Sitemapobject> Sitemapobjects { get; set; } = null!;

    public virtual DbSet<SitemapobjectLanguage> SitemapobjectLanguages { get; set; } = null!;

    public virtual DbSet<SitemapobjectPage> SitemapobjectPages { get; set; } = null!;

    public virtual DbSet<SitemapobjectRight> SitemapobjectRights { get; set; } = null!;

    public virtual DbSet<Social> Socials { get; set; } = null!;

    public virtual DbSet<SocialCache> SocialCaches { get; set; } = null!;

    public virtual DbSet<SocialResponse> SocialResponses { get; set; } = null!;

    public virtual DbSet<Special> Specials { get; set; } = null!;

    public virtual DbSet<Statistic> Statistics { get; set; } = null!;

    public virtual DbSet<User> Users { get; set; } = null!;

    public virtual DbSet<UserOep> UserOeps { get; set; } = null!;

    public virtual DbSet<Usergroup> Usergroups { get; set; } = null!;

    public virtual DbSet<UsergroupUser> UsergroupUsers { get; set; } = null!;

    public virtual DbSet<Website> Websites { get; set; } = null!;

    public virtual DbSet<WebsiteLanguage> WebsiteLanguages { get; set; } = null!;

    public virtual DbSet<WebsiteRight> WebsiteRights { get; set; } = null!;

    public virtual DbSet<WebsiteStylesheet> WebsiteStylesheets { get; set; } = null!;
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        IEntityTypeConfiguration<DitcmsInfo>? cfDitcmsInfo;
        IEntityTypeConfiguration<Event>? cfEvent;
        IEntityTypeConfiguration<Favorite>? cfFavorite;
        IEntityTypeConfiguration<FormCcontact>? cfFormCcontact;
        IEntityTypeConfiguration<FormContact>? cfFormContact;
        IEntityTypeConfiguration<FormInfoTekstNieuwsflash>? cfFormInfoTekstNieuwsflash;
        IEntityTypeConfiguration<FormTestForm>? cfFormTestForm;
        IEntityTypeConfiguration<Groupright1>? cfGroupright1;
        IEntityTypeConfiguration<Groupright>? cfGroupright;
        IEntityTypeConfiguration<Iva>? cfIva;
        IEntityTypeConfiguration<IvaItem>? cfIvaItem;
        IEntityTypeConfiguration<Language>? cfLanguage;
        IEntityTypeConfiguration<LanguageSite>? cfLanguageSite;
        IEntityTypeConfiguration<Mailtemplate>? cfMailtemplate;
        IEntityTypeConfiguration<MailtemplateTemplate>? cfMailtemplateTemplate;
        IEntityTypeConfiguration<ManualBarcode>? cfManualBarcode;
        IEntityTypeConfiguration<Manufacturer>? cfManufacturer;
        IEntityTypeConfiguration<ModArticle>? cfModArticle;
        IEntityTypeConfiguration<ModArticlesArticle>? cfModArticlesArticle;
        IEntityTypeConfiguration<ModArticlesArticleRelated>? cfModArticlesArticleRelated;
        IEntityTypeConfiguration<ModArticlesArticleRevision>? cfModArticlesArticleRevision;
        IEntityTypeConfiguration<ModArticlesArticleToCategory>? cfModArticlesArticleToCategory;
        IEntityTypeConfiguration<ModArticlesArticleToTag>? cfModArticlesArticleToTag;
        IEntityTypeConfiguration<ModArticlesCategory>? cfModArticlesCategory;
        IEntityTypeConfiguration<ModArticlesChangelog>? cfModArticlesChangelog;
        IEntityTypeConfiguration<ModArticlesComment>? cfModArticlesComment;
        IEntityTypeConfiguration<ModArticlesTag>? cfModArticlesTag;
        IEntityTypeConfiguration<ModArticlesVote>? cfModArticlesVote;
        IEntityTypeConfiguration<ModBanner>? cfModBanner;
        IEntityTypeConfiguration<ModBannerImage>? cfModBannerImage;
        IEntityTypeConfiguration<ModBannerStat>? cfModBannerStat;
        IEntityTypeConfiguration<ModClubAgegroup>? cfModClubAgeGroup;
        IEntityTypeConfiguration<ModClubConfig>? cfModClubConfig;
        IEntityTypeConfiguration<ModClubEvent>? cfModClubEvent;
        IEntityTypeConfiguration<ModClubEventComment>? cfModClubEventComment;
        IEntityTypeConfiguration<ModClubEventDate>? cfModClubEventDate;
        IEntityTypeConfiguration<ModClubEventImage>? cfModClubEventImage;
        IEntityTypeConfiguration<ModClubEventMembertype>? cfModClubEventMembertype;
        IEntityTypeConfiguration<ModClubEventOrganisator>? cfModClubEventOrganisator;
        IEntityTypeConfiguration<ModClubNotification>? cfModclubNotifation;
        IEntityTypeConfiguration<ModClubTag>? cfModClubTag;
        IEntityTypeConfiguration<ModClubTransaction>? cfModClubTransaction;
        IEntityTypeConfiguration<ModClubUser>? cfModClubUser;
        IEntityTypeConfiguration<ModClubUserAuth>? cfModClubUserAuth;
        IEntityTypeConfiguration<ModClubUserBlacklist>? cfModClubUserBlacklist;
        IEntityTypeConfiguration<ModClubUserEvent>? cfModClubUserEvent;
        IEntityTypeConfiguration<ModClubUserOld>? cfModClubUserOld;
        IEntityTypeConfiguration<ModClubUserSubscription>? cfModClubUserSubscription;
        IEntityTypeConfiguration<ModClubWallpost>? cfModClubWallPost;
        IEntityTypeConfiguration<ModClubWallpostComment>? cfModClubWallpostComment;
        IEntityTypeConfiguration<ModClubWallpostImage>? cfModClubWallpostImage;
        IEntityTypeConfiguration<ModCommunityAddress>? cfModCommunityAddress;
        IEntityTypeConfiguration<ModCommunityGroup>? cfModCommunityGroup;
        IEntityTypeConfiguration<ModCommunityMailtemplate>? cfModCommunityMailtemplate;
        IEntityTypeConfiguration<ModCommunityModule>? cfModCommuninityModule;
        IEntityTypeConfiguration<ModCommunityModuleInstance>? cfModCommunityModuleInstance;
        IEntityTypeConfiguration<ModCommunityRegister>? cfModCommunityRegister;
        IEntityTypeConfiguration<ModCommunitySignup>? cfModCommunitySignup;
        IEntityTypeConfiguration<ModCommunityTemplateModuleinstance>? cfModCommunityTemplateModule;
        IEntityTypeConfiguration<ModCommunityUser>? cfModCommunityUser;
        IEntityTypeConfiguration<ModCommunityView>? cfModCommunityView;
        IEntityTypeConfiguration<ModForm>? cfModForm;
        IEntityTypeConfiguration<ModFormChoice> cfModFormChoice;
        IEntityTypeConfiguration<ModFormField> cfModFormField;
        IEntityTypeConfiguration<ModForum>? cfModForum;
        IEntityTypeConfiguration<ModForumCategory>? cfModForumCategory;
        IEntityTypeConfiguration<ModForumForum>? cfModForumForum;
        IEntityTypeConfiguration<ModForumPost>? cfModForumPost;
        IEntityTypeConfiguration<ModForumUser>? cfModForumUser;
        IEntityTypeConfiguration<ModLink>? cfModLink;
        IEntityTypeConfiguration<ModLinksLink>? cfModLinksLink;
        IEntityTypeConfiguration<ModMailinglist>? cfModMailinglist;
        IEntityTypeConfiguration<ModMailinglistArchive>? cfModMailinglistArchive;
        IEntityTypeConfiguration<ModMailinglistBlockType>? cfModMailinglistBlockType;
        IEntityTypeConfiguration<ModMailinglistEasyblock>? cfModMailinglistEasyblock;
        IEntityTypeConfiguration<ModMailinglistEasyimg>? cfModMailinglistEasyimg;
        IEntityTypeConfiguration<ModMailinglistEasymail>? cfModMailinglistEasymail;
        IEntityTypeConfiguration<ModMailinglistMailOption>? cfModMailinglistMailOption;
        IEntityTypeConfiguration<ModMailinglistProfile>? cfModMailinglistProfile;
        IEntityTypeConfiguration<ModMailinglistProfilesSubscription>? cfModMailinglistProfilesSubscription;
        IEntityTypeConfiguration<ModMailinglistSaved>? cfModMailinglistSaved;
        IEntityTypeConfiguration<ModMailinglistServer>? cfModMailinglistServer;
        IEntityTypeConfiguration<ModMailinglistSubscription>? cfModMailinglistSubscription;
        IEntityTypeConfiguration<ModMailinglistSubscription2>? cfModMailinglistSubscription2;
        IEntityTypeConfiguration<ModMailinglistTemplate>? cfModMailinglistTemplate; ;
        IEntityTypeConfiguration<ModPoll>? cfModPoll;
        IEntityTypeConfiguration<ModPollClubVoter>? cfModPollClubVoter;
        IEntityTypeConfiguration<ModPollOption>? cfModPollOption;
        IEntityTypeConfiguration<ModPollTranslation>? cfModPollTranslation;
        IEntityTypeConfiguration<ModPollVoter>? cfModPollVoter;
        IEntityTypeConfiguration<ModSimpleimage>? cfModSimpleimage;
        IEntityTypeConfiguration<ModSimpleimageImage>? cfModSimpleimageImage;
        IEntityTypeConfiguration<ModSocialModuleinstance>? cfModSocialModuleinstance;
        IEntityTypeConfiguration<ModTweet>? cfModTweet;
        IEntityTypeConfiguration<Module>? cfModule;
        IEntityTypeConfiguration<Moduleinstance>? cfModuleInstance;
        IEntityTypeConfiguration<Moduleright>? cfModuleright;
        IEntityTypeConfiguration<Owner>? cfOwner;
        IEntityTypeConfiguration<Page>? cfPage;
        IEntityTypeConfiguration<PageLanguage>? cfPageLanguage;
        IEntityTypeConfiguration<PageModuleinstance>? cfPageModuleinstance;
        IEntityTypeConfiguration<Pageview>? cfPageview;
        IEntityTypeConfiguration<Searchtable>? cfSearchtable;
        IEntityTypeConfiguration<Security>? cfSecurity;
        IEntityTypeConfiguration<SecurityIp>? cfSecurityIp;
        IEntityTypeConfiguration<Sitemapobject>? cfSitemapobject;
        IEntityTypeConfiguration<SitemapobjectLanguage>? cfSitemapobjectLanguage;
        IEntityTypeConfiguration<SitemapobjectPage>? cfSitemapobjectPage;
        IEntityTypeConfiguration<SitemapobjectRight>? cfSitemapobjectRight;
        IEntityTypeConfiguration<Social>? cfSocial;
        IEntityTypeConfiguration<SocialCache>? cfSocialCache;
        IEntityTypeConfiguration<SocialResponse>? cfSocialResponse;
        IEntityTypeConfiguration<Special>? cfSpecial;
        IEntityTypeConfiguration<Statistic>? cfStatistic;
        IEntityTypeConfiguration<User>? cfUser = null;
        IEntityTypeConfiguration<UserOep>? cfUserOep;
        IEntityTypeConfiguration<Usergroup>? cfUsergroup;
        IEntityTypeConfiguration<UsergroupUser>? cfUsergroupuser;
        IEntityTypeConfiguration<Website>? cfWebsite;
        IEntityTypeConfiguration<WebsiteLanguage>? cfWebsiteLanguage;
        IEntityTypeConfiguration<WebsiteRight>? cfWebsiteRight;
        IEntityTypeConfiguration<WebsiteStylesheet>? cfWebsiteStylesheet;

        Console.WriteLine(Database.ProviderName);
        switch (Database.ProviderName)
        {
            case "Microsoft.EntityFrameworkCore.Sqlite":
                cfDitcmsInfo = new DitCmdInfoSqConfiguration();
                cfEvent = new EventSqConfiguration();
                cfFavorite = new FavoriteSqConfiguration();
                cfFormCcontact = new FormCcontactSqConfiguration();
                cfFormContact = new FormContactSqConfiguration();
                cfFormTestForm = new FormTestFormSqConfiguration();
                cfFormInfoTekstNieuwsflash = new FormInfoTextNieuwsflashSqConfiguration();
                cfGroupright1 = new Groupright1SqConfiguration();
                cfGroupright = new GrouprightSqConfiguration();
                cfIva = new IvaSqConfiguration();
                cfIvaItem = new IvaItemSqConfiguration();
                cfLanguage = new LanguageSqConfiguration();
                cfLanguageSite = new LanguageSiteSqConfiguration();
                cfMailtemplate = new MailtemplateSqConfiguration();
                cfMailtemplateTemplate = new MailtemplateTemplateSqConfiguration();
                cfManualBarcode = new ManualBarcodeSqConfiguration();
                cfManufacturer = new ManufacturerSqConfiguration();
                cfModArticle = new ModArticleSqConfiguration();
                cfModArticlesArticle = new ModArticleArticleSqConfiguration();
                cfModArticlesArticleRelated = new ModArticlesArticleRelatedSqConfiguration();
                cfModArticlesArticleRevision = new ModArticlesArticleRevisionSqConfiguration();
                cfModArticlesArticleToCategory = new ModArticlesArticleToCategorySqConfiguration();
                cfModArticlesArticleToTag = new ModArticlesArticleToTagSqConfiguration();
                cfModArticlesCategory = new ModArticlesCategorySqConfiguration();
                cfModArticlesChangelog = new ModArticlesChangelogSqConfiguration();
                cfModArticlesComment = new ModArticlesCommentSqConfiguration();
                cfModArticlesTag = new ModArticlesTagSqConfiguration();
                cfModArticlesVote = new ModArticlesVoteSqConfiguration();
                cfModBanner = new ModBannerSqConfiguration();
                cfModBannerImage = new ModBannerImageSqConfiguration();
                cfModBannerStat = new ModBannerStatSqConfiguration();
                cfModClubAgeGroup = new ModClubAgegroupSqConfiguration();
                cfModClubConfig = new ModClubConfigSqConfiguration();
                cfModClubEvent = new ModClubEventSqConfiguration();
                cfModClubEventComment = new ModClubEventCommentSqConfiguration();
                cfModClubEventDate = new ModClubEventDateSqConfiguration();
                cfModClubEventImage = new ModClubEventImageSqConfiguration();
                cfModClubEventMembertype = new ModClubEventMembertypeSqConfiguration();
                cfModClubEventOrganisator = new ModClubEventOrganisatorSqConfiguration();
                cfModclubNotifation = new ModClubNotificationSqConfiguration();
                cfModClubTag = new ModClubTagSqConfiguration();
                cfModClubTransaction = new ModClubTransactionSqConfiguration();
                cfModClubUser = new ModClubUserSqConfiguration();
                cfModClubUserAuth = new ModClubUserAuthSqConfiguration();
                cfModClubUserBlacklist = new ModClubUserBlacklistSqConfiguration();
                cfModClubUserEvent = new ModClubUserEventSqConfiguration();
                cfModClubUserOld = new ModClubUserOldSqConfiguration();
                cfModClubUserSubscription = new ModClubUserSubscriptionSqConfiguration();
                cfModClubWallPost = new ModClubWallPostSqConfiguration();
                cfModClubWallpostComment = new ModClubWallpostCommentSqConfiguration();
                cfModClubWallpostImage = new ModClubWallpostImageSqConfiguration();
                cfModCommunityAddress = new ModCommunityAddressSqConfiguration();
                cfModCommunityGroup = new ModCommunityGroupSqConfiguration();
                cfModCommunityMailtemplate = new ModCommunityMailtemplateSqConfiguration();
                cfModCommuninityModule = new ModCommunityModuleSqConfiguration();
                cfModCommunityModuleInstance = new ModCommunityModuleInstanceSqConfiguration();
                cfModCommunityRegister = new ModCommunityRegisterSqConfiguration();
                cfModCommunitySignup = new ModCommunitySignupSqConfiguration();
                cfModCommunityTemplateModule = new ModCommunityTemplateModuleinstanceSqConfiguration();
                cfModCommunityUser = new ModCommunityUserSqConfiguration();
                cfModCommunityView = new ModCommunityViewSqConfiguration();
                cfModForm = new ModFormSqConfiguration();
                cfModFormChoice = new ModFormChoiceSqConfiguration();
                cfModFormField = new ModFormFieldSqConfiguration();
                cfModForum = new ModForumSqConfiguration();
                cfModForumCategory = new ModForumCategorySqConfiguration();
                cfModForumForum = new ModForumForumSqConfiguration();
                cfModForumPost = new ModForumPostSqConfiguration();
                cfModForumUser = new ModForumUserSqConfiguration();
                cfModLink = new ModLinkSqConfiguration();
                cfModLinksLink = new ModLinksLinkSqConfiguration();
                cfModMailinglist = new ModMailinglistSqConfiguration();
                cfModMailinglistArchive = new ModMailinglistArchiveSqConfiguration();
                cfModMailinglistBlockType = new ModMailinglistBlockTypeSqConfiguration();
                cfModMailinglistEasyblock = new ModMailinglistEasyblockSqConfiguration();
                cfModMailinglistEasyimg = new ModMailinglistEasyimgSqConfiguration();
                cfModMailinglistEasymail = new ModMailinglistEasymailSqConfiguration();
                cfModMailinglistMailOption = new ModMailinglistMailOptionSqConfiguration();
                cfModMailinglistProfile = new ModMailinglistProfileSqConfiguration();
                cfModMailinglistProfilesSubscription = new ModMailinglistProfilesSubscriptionSqConfiguration();
                cfModMailinglistSaved = new ModMailinglistSavedSqConfiguration();
                cfModMailinglistServer = new ModMailinglistServerSqConfiguration();
                cfModMailinglistSubscription = new ModMailinglistSubscriptionSqConfiguration();
                cfModMailinglistSubscription2 = new ModMailinglistSubscription2SqConfiguration();
                cfModMailinglistTemplate = new ModMailinglistTemplateSqConfiguration();
                cfModPoll = new ModPollSqConfiguration();
                cfModPollClubVoter = new ModPollClubVoterSqConfiguration();
                cfModPollOption = new ModPollOptionSqConfiguration();
                cfModPollTranslation = new ModPollTranslationSqConfiguration();
                cfModPollVoter = new ModPollVoterSqConfiguration();
                cfModSimpleimage = new ModSimpleimageSqConfiguration();
                cfModSimpleimageImage = new ModSimpleimageImageSqConfiguration();
                cfModSocialModuleinstance = new ModSocialModuleinstanceSqConfiguration();
                cfModTweet = new ModTweetSqConfiguration();
                cfModule = new ModuleSqConfiguration();
                cfModuleInstance = new ModuleinstanceSqConfiguration();
                cfModuleright = new ModulerightSqConfiguration();
                cfOwner = new OwnerSqConfiguration();
                cfPage = new PageSqConfiguration();
                cfPageLanguage = new PageLanguageSqConfiguration();
                cfPageModuleinstance = new PageModuleinstanceSqConfiguration();
                cfPageview = new PageviewSqConfiguration();
                cfSearchtable = new SearchtableSqConfiguration();
                cfSecurity = new SecuritySqConfiguration();
                cfSecurityIp = new SecurityIpSqConfiguration();
                cfSitemapobject = new SitemapobjectSqConfiguration();
                cfSitemapobjectLanguage = new SitemapobjectLanguageSqConfiguration();
                cfSitemapobjectPage = new SitemapobjectPageSqConfiguration();
                cfSitemapobjectRight = new SitemapobjectRightSqConfiguration();
                cfSocial = new SocialSqConfiguration();
                cfSocialCache = new SocialCacheSqConfiguration();
                cfSocialResponse = new SocialResponseSqConfiguration();
                cfSpecial = new SpecialSqConfiguration();
                cfStatistic = new StatisticSqConfiguration();
                //cfUser = new UserSqConfiguration(); // configured within appDbContext => identity
                cfUser = null!;
                cfUserOep = new UserOepSqConfiguration();
                cfUsergroup = new UsergroupSqConfiguration();
                cfUsergroupuser = new UsergroupUserSqConfiguration();
                cfWebsite = new WebsiteSqConfiguration();
                cfWebsiteLanguage = new WebsiteLanguageSqConfiguration();
                cfWebsiteRight = new WebsiteRightSqConfiguration();
                cfWebsiteStylesheet = new WebsiteStylesheetSqConfiguration();
                break;
            default:
                cfDitcmsInfo = new DitcmsInfoConfiguration();
                cfEvent = new EventConfiguration();
                cfFavorite = new FavoriteConfiguration();
                cfFormCcontact = new FormCcontactConfiguration();
                cfFormContact = new FormContactSqConfiguration();
                cfFormInfoTekstNieuwsflash = new FormInfoTextNieuwsflashConfiguration();
                cfFormTestForm = new FormTestFormSqConfiguration();
                cfGroupright1 = new Groupright1Configuration();
                cfGroupright = new GrouprightConfiguration();
                cfIva = new IvaConfiguration();
                cfIvaItem = new IvaItemConfiguration();
                cfLanguage = new LanguageSqConfiguration();
                cfLanguageSite = new LanguageSiteConfiguration();
                cfMailtemplate = new MailtemplateConfiguration();
                cfMailtemplateTemplate = new MailtemplateTemplateSqConfiguration();
                cfManualBarcode = new ManualBarcodeSqConfiguration();
                cfManufacturer = new ManufacturerConfiguration();
                cfModArticle = new ModArticleConfiguration();
                cfModArticlesArticle = new ModArticleArticleSqConfiguration();
                cfModArticlesArticleRelated = new ModArticlesArticleRelatedConfiguration();
                cfModArticlesArticleRevision = new ModArticlesArticleRevisionConfiguration();
                cfModArticlesArticleToCategory = new ModArticlesArticleToCategoryConfiguration();
                cfModArticlesArticleToTag = new ModArticlesArticleToTagConfiguration();
                cfModArticlesCategory = new ModArticlesCategoryConfiguration();
                cfModArticlesChangelog = new ModArticlesChangelogConfiguration();
                cfModArticlesComment = new ModArticlesCommentConfiguration();
                cfModArticlesTag = new ModArticlesTagConfiguration();
                cfModArticlesVote = new ModArticlesVoteConfiguration();
                cfModBanner = new ModBannerConfiguration();
                cfModBannerImage = new ModBannerImageConfiguration();
                cfModBannerStat = new ModBannerStatConfiguration();
                cfModClubAgeGroup = new ModClubAgegroupConfiguration();
                cfModClubConfig = new ModClubConfigConfiguration();
                cfModClubEvent = new ModClubEventConfiguration();
                cfModClubEventComment = new ModClubEventCommentConfiguration();
                cfModClubEventDate = new ModClubEventDateConfiguration();
                cfModClubEventImage = new ModClubEventImageConfiguration();
                cfModClubEventMembertype = new ModClubEventMembertypeConfiguration();
                cfModClubEventOrganisator = new ModClubEventOrganisatorConfiguration();
                cfModclubNotifation = new ModClubNotificationConfiguration();
                cfModClubTag = new ModClubTagConfiguration();
                cfModClubTransaction = new ModClubTransactionConfiguration();
                cfModClubUser = new ModClubUserConfiguration();
                cfModClubUserAuth = new ModClubUserAuthConfiguration();
                cfModClubUserBlacklist = new ModClubUserBlacklistConfiguration();
                cfModClubUserEvent = new ModClubUserEventConfiguration();
                cfModClubUserOld = new ModClubUserOldConfiguration();
                cfModClubUserSubscription = new ModClubUserSubscriptionConfiguration();
                cfModClubWallPost = new ModClubWallPostConfiguration();
                cfModClubWallpostComment = new ModClubWallpostCommentConfiguration();
                cfModClubWallpostImage = new ModClubWallpostImageConfiguration();
                cfModCommunityAddress = new ModCommunityAddressConfiguration();
                cfModCommunityGroup = new ModCommunityGroupConfiguration();
                cfModCommunityMailtemplate = new ModCommunityMailtemplateConfiguration();
                cfModCommuninityModule = new ModCommunityModuleConfiguration();
                cfModCommunityModuleInstance = new ModCommunityModuleInstanceConfiguration();
                cfModCommunityRegister = new ModCommunityRegisterConfiguration();
                cfModCommunitySignup = new ModCommunitySignupConfiguration();
                cfModCommunityTemplateModule = new ModCommunityTemplateModuleinstanceConfiguration();
                cfModCommunityUser = new ModCommunityUserConfiguration();
                cfModCommunityView = new ModCommunityViewConfiguration();
                cfModForm = new ModFormConfiguration();
                cfModFormChoice = new ModFormChoiceConfiguration();
                cfModFormField = new ModFormFieldConfiguration();
                cfModForum = new ModForumConfiguration();
                cfModForumCategory = new ModForumCategoryConfiguration();
                cfModForumForum = new ModForumForumConfiguration();
                cfModForumPost = new ModForumPostConfiguration();
                cfModForumUser = new ModForumUserConfiguration();
                cfModLink = new ModLinkConfiguration();
                cfModLinksLink = new ModLinksLinkConfiguration();
                cfModMailinglist = new ModMailinglistConfiguration();
                cfModMailinglistArchive = new ModMailinglistArchiveConfiguration();
                cfModMailinglistBlockType = new ModMailinglistBlockTypeConfiguration();
                cfModMailinglistEasyblock = new ModMailinglistEasyblockConfiguration();
                cfModMailinglistEasyimg = new ModMailinglistEasyimgConfiguration();
                cfModMailinglistEasymail = new ModMailinglistEasymailConfiguration();
                cfModMailinglistMailOption = new ModMailinglistMailOptionConfiguration();
                cfModMailinglistProfile = new ModMailinglistProfileConfiguration();
                cfModMailinglistProfilesSubscription = new ModMailinglistProfilesSubscriptionConfiguration();
                cfModMailinglistSaved = new ModMailinglistSavedConfiguration();
                cfModMailinglistServer = new ModMailinglistServerConfiguration();
                cfModMailinglistSubscription = new ModMailinglistSubscriptionConfiguration();
                cfModMailinglistSubscription2 = new ModMailinglistSubscription2Configuration();
                cfModMailinglistTemplate = new ModMailinglistTemplateConfiguration();
                cfModPoll = new ModPollConfiguration();
                cfModPollClubVoter = new ModPollClubVoterConfiguration();
                cfModPollOption = new ModPollOptionConfiguration();
                cfModPollTranslation = new ModPollTranslationConfiguration();
                cfModPollVoter = new ModPollVoterConfiguration();
                cfModSimpleimage = new ModSimpleimageConfiguration();
                cfModSimpleimageImage = new ModSimpleimageImageConfiguration();
                cfModSocialModuleinstance = new ModSocialModuleinstanceConfiguration();
                cfModTweet = new ModTweetConfiguration();
                cfModule = new ModuleConfiguration();
                cfModuleInstance = new ModuleinstanceConfiguration();
                cfModuleright = new ModulerightConfiguration();
                cfOwner = new OwnerConfiguration();
                cfPage = new PageConfiguration();
                cfPageLanguage = new PageLanguageConfiguration();
                cfPageModuleinstance = new PageModuleinstanceConfiguration();
                cfPageview = new PageviewConfiguration();
                cfSearchtable = new SearchtableConfiguration();
                cfSecurity = new SecurityConfiguration();
                cfSecurityIp = new SecurityIpConfiguration();
                cfSitemapobject = new SitemapobjectConfiguration();
                cfSitemapobjectLanguage = new SitemapobjectLanguageConfiguration();
                cfSitemapobjectPage = new SitemapobjectPageConfiguration();
                cfSitemapobjectRight = new SitemapobjectRightConfiguration();
                cfSocial = new SocialConfiguration();
                cfSocialCache = new SocialCacheConfiguration();
                cfSocialResponse = new SocialResponseConfiguration();
                cfSpecial = new SpecialConfiguration();
                cfStatistic = new StatisticConfiguration();
#if NET8_0
                cfUser = new UserConfiguration();
#endif
                cfUserOep = new UserOepConfiguration();
                cfUsergroup = new UsergroupConfiguration();
                cfUsergroupuser = new UsergroupUserConfiguration();
                cfWebsite = new WebsiteConfiguration();
                cfWebsiteLanguage = new WebsiteLanguageConfiguration();
                cfWebsiteRight = new WebsiteRightConfiguration();
                cfWebsiteStylesheet = new WebsiteStylesheetConfiguration();
                break;
        }        
        modelBuilder.ApplyConfiguration(new AccountingConfiguration());
        modelBuilder.ApplyConfiguration(new CountryConfiguration());
        modelBuilder.ApplyConfiguration(cfDitcmsInfo);
        modelBuilder.ApplyConfiguration(cfEvent);
        modelBuilder.ApplyConfiguration(cfFavorite);
        modelBuilder.ApplyConfiguration(cfFormCcontact);
        modelBuilder.ApplyConfiguration(cfFormContact);
        modelBuilder.ApplyConfiguration(cfFormInfoTekstNieuwsflash);
        modelBuilder.ApplyConfiguration(cfFormTestForm);
        modelBuilder.ApplyConfiguration(cfGroupright);
        modelBuilder.ApplyConfiguration(cfGroupright1);
        modelBuilder.ApplyConfiguration(cfIva);
        modelBuilder.ApplyConfiguration(cfIvaItem);
        modelBuilder.ApplyConfiguration(cfLanguage);
        modelBuilder.ApplyConfiguration(cfLanguageSite);
        modelBuilder.ApplyConfiguration(cfMailtemplate);
        modelBuilder.ApplyConfiguration(cfMailtemplateTemplate);
        modelBuilder.ApplyConfiguration(cfManualBarcode);
        modelBuilder.ApplyConfiguration(cfManufacturer);
        modelBuilder.ApplyConfiguration(cfModArticle);
        modelBuilder.ApplyConfiguration(cfModArticlesArticle);        
        modelBuilder.ApplyConfiguration(cfModArticlesArticleRelated);
        modelBuilder.ApplyConfiguration(cfModArticlesArticleRevision);
        modelBuilder.ApplyConfiguration(cfModArticlesArticleToCategory);
        modelBuilder.ApplyConfiguration(cfModArticlesArticleToTag);
        modelBuilder.ApplyConfiguration(cfModArticlesCategory);
        modelBuilder.ApplyConfiguration(cfModArticlesChangelog);
        modelBuilder.ApplyConfiguration(cfModArticlesComment);
        modelBuilder.ApplyConfiguration(cfModArticlesTag);
        modelBuilder.ApplyConfiguration(cfModArticlesVote);
        modelBuilder.ApplyConfiguration(cfModBanner);
        modelBuilder.ApplyConfiguration(cfModBannerImage);
        modelBuilder.ApplyConfiguration(cfModBannerStat);
        modelBuilder.ApplyConfiguration(cfModClubAgeGroup);
        modelBuilder.ApplyConfiguration(cfModClubConfig);
        modelBuilder.ApplyConfiguration(cfModClubEvent);
        modelBuilder.ApplyConfiguration(cfModClubEventComment);
        modelBuilder.ApplyConfiguration(cfModClubEventDate);
        modelBuilder.ApplyConfiguration(cfModClubEventImage);
        modelBuilder.ApplyConfiguration(cfModClubEventMembertype);
        modelBuilder.ApplyConfiguration(cfModClubEventOrganisator);
        modelBuilder.ApplyConfiguration(cfModclubNotifation);
        modelBuilder.ApplyConfiguration(cfModClubTag);
        modelBuilder.ApplyConfiguration(cfModClubTransaction);
        modelBuilder.ApplyConfiguration(cfModClubUser);
        modelBuilder.ApplyConfiguration(cfModClubUserAuth);
        modelBuilder.ApplyConfiguration(cfModClubUserBlacklist);
        modelBuilder.ApplyConfiguration(cfModClubUserEvent);
        modelBuilder.ApplyConfiguration(cfModClubUserOld);
        modelBuilder.ApplyConfiguration(cfModClubUserSubscription);
        modelBuilder.ApplyConfiguration(cfModClubWallPost);
        modelBuilder.ApplyConfiguration(cfModClubWallpostComment);
        modelBuilder.ApplyConfiguration(cfModClubWallpostImage);
        modelBuilder.ApplyConfiguration(cfModCommunityAddress);
        modelBuilder.ApplyConfiguration(cfModCommunityGroup);
        modelBuilder.ApplyConfiguration(cfModCommunityMailtemplate);
        modelBuilder.ApplyConfiguration(cfModCommuninityModule);
        modelBuilder.ApplyConfiguration(cfModCommunityModuleInstance);
        modelBuilder.ApplyConfiguration(cfModCommunityRegister);
        modelBuilder.ApplyConfiguration(cfModCommunitySignup);
        modelBuilder.ApplyConfiguration(cfModCommunityModuleInstance);
        modelBuilder.ApplyConfiguration(cfModCommunityUser);
        modelBuilder.ApplyConfiguration(cfModCommunityView);
        modelBuilder.ApplyConfiguration(cfModForm);
        modelBuilder.ApplyConfiguration(cfModFormChoice);
        modelBuilder.ApplyConfiguration(cfModFormField);
        modelBuilder.ApplyConfiguration(cfModForum);
        modelBuilder.ApplyConfiguration(cfModForumCategory);
        modelBuilder.ApplyConfiguration(cfModForumForum);
        modelBuilder.ApplyConfiguration(cfModForumPost);
        modelBuilder.ApplyConfiguration(cfModForumUser);
        modelBuilder.ApplyConfiguration(cfModLink);
        modelBuilder.ApplyConfiguration(cfModLinksLink);
        modelBuilder.ApplyConfiguration(cfModMailinglist);
        modelBuilder.ApplyConfiguration(cfModMailinglistArchive);
        modelBuilder.ApplyConfiguration(cfModMailinglistBlockType);
        modelBuilder.ApplyConfiguration(cfModMailinglistEasyblock);
        modelBuilder.ApplyConfiguration(cfModMailinglistEasyimg);
        modelBuilder.ApplyConfiguration(cfModMailinglistEasymail);
        modelBuilder.ApplyConfiguration(cfModMailinglistMailOption);
        modelBuilder.ApplyConfiguration(cfModMailinglistProfile);
        modelBuilder.ApplyConfiguration(cfModMailinglistProfilesSubscription);        
        modelBuilder.ApplyConfiguration(cfModMailinglistSaved);
        modelBuilder.ApplyConfiguration(cfModMailinglistServer);
        modelBuilder.ApplyConfiguration(cfModMailinglistSubscription);
        modelBuilder.ApplyConfiguration(cfModMailinglistSubscription2);
        modelBuilder.ApplyConfiguration(cfModMailinglistTemplate);
        modelBuilder.ApplyConfiguration(cfModPoll);
        modelBuilder.ApplyConfiguration(cfModPollClubVoter);
        modelBuilder.ApplyConfiguration(cfModPollOption);
        modelBuilder.ApplyConfiguration(cfModPollTranslation);
        modelBuilder.ApplyConfiguration(cfModPollVoter);
        modelBuilder.ApplyConfiguration(cfModSimpleimage);
        modelBuilder.ApplyConfiguration(cfModSimpleimageImage);
        modelBuilder.ApplyConfiguration(cfModSocialModuleinstance);
        modelBuilder.ApplyConfiguration(cfModTweet);
        modelBuilder.ApplyConfiguration(cfModule);
        modelBuilder.ApplyConfiguration(cfModuleInstance);
        modelBuilder.ApplyConfiguration(cfModuleright);
        modelBuilder.ApplyConfiguration(cfOwner);
        modelBuilder.ApplyConfiguration(cfPage);
        modelBuilder.ApplyConfiguration(cfPageLanguage);
        modelBuilder.ApplyConfiguration(cfPageModuleinstance);
        modelBuilder.ApplyConfiguration(cfPageview);
        modelBuilder.ApplyConfiguration(cfSearchtable);
        modelBuilder.ApplyConfiguration(cfSecurity);
        modelBuilder.ApplyConfiguration(cfSecurityIp);
        modelBuilder.ApplyConfiguration(cfSitemapobject);
        modelBuilder.ApplyConfiguration(cfSitemapobjectLanguage);
        modelBuilder.ApplyConfiguration(cfSitemapobjectPage);
        modelBuilder.ApplyConfiguration(cfSitemapobjectRight);
        modelBuilder.ApplyConfiguration(cfSocial);
        modelBuilder.ApplyConfiguration(cfSocialCache);
        modelBuilder.ApplyConfiguration(cfSocialResponse);
        modelBuilder.ApplyConfiguration(cfSpecial);
        modelBuilder.ApplyConfiguration(cfStatistic);
        if(cfUser != null)
        {
            modelBuilder.ApplyConfiguration(cfUser);
        }
        
        modelBuilder.ApplyConfiguration(cfUserOep);
        modelBuilder.ApplyConfiguration(cfUsergroup);
        modelBuilder.ApplyConfiguration(cfUsergroupuser);
        modelBuilder.ApplyConfiguration(cfWebsite);
        modelBuilder.ApplyConfiguration(cfWebsiteLanguage);
        modelBuilder.ApplyConfiguration(cfWebsiteRight);
        modelBuilder.ApplyConfiguration(cfWebsiteStylesheet);
        
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
