namespace SchoolERP.Application.Common.Options;

// Content branding for emails/UI -- deliberately separate from SmtpOptions
// (which is transport config: host/port/credentials). This is a placeholder
// for the real School entity that arrives in Phase 3 (Academic Structure);
// single-school deployment (locked decision, design doc Section 32) means a
// config value is enough for now instead of a database lookup.
public class SchoolBrandingOptions
{
    public const string SectionName = "School";

    public string Name { get; set; } = "SchoolERP";
}
