using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.MasterDocuments;

public class IngestModel : PageModel
{
    private readonly IMasterDocumentCatalogService _catalogService;

    public IngestModel(IMasterDocumentCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public IReadOnlyCollection<MasterDocumentWorkflowStage> Stages { get; } = Enum.GetValues<MasterDocumentWorkflowStage>();
    public IReadOnlyCollection<MasterDocumentTaskSeverity> Severities { get; } = Enum.GetValues<MasterDocumentTaskSeverity>();

    public void OnGet()
    {
        if (Input.Checklist.Count == 0)
        {
            Input.Checklist.Add(new ChecklistInputModel { ChecklistName = "Structure", Category = "Content", Item = "Purpose section", Severity = MasterDocumentTaskSeverity.High, Sequence = 1, IsMandatory = true, RequiredRole = "Reviewer" });
            Input.Checklist.Add(new ChecklistInputModel { ChecklistName = "Compliance", Category = "Regulatory", Item = "Approval block present", Severity = MasterDocumentTaskSeverity.Critical, Sequence = 2, IsMandatory = true, RequiredRole = "Approver" });
        }

        if (Input.References.Count == 0)
        {
            Input.References.Add(new ReferenceInputModel { SourceName = "SAHPRA", ReferenceType = "Regulation", BacklinkCount = 1, LinkMetadataJson = "{}" });
        }

        if (Input.Relevance.Count == 0)
        {
            Input.Relevance.Add(new RelevanceInputModel { LinkType = "Process", TargetDisplay = "Select associated process", AccessScope = "Global", MetadataJson = "{}" });
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (Input.File is null)
        {
            ModelState.AddModelError(string.Empty, "Primary file is required.");
            return Page();
        }

        var checklist = Input.Checklist
            .Where(c => !string.IsNullOrWhiteSpace(c.Item))
            .Select(c => new MasterDocumentChecklistInput(
                ChecklistName: string.IsNullOrWhiteSpace(c.ChecklistName) ? "General" : c.ChecklistName!,
                Category: string.IsNullOrWhiteSpace(c.Category) ? "General" : c.Category!,
                Item: c.Item!,
                IsMandatory: c.IsMandatory,
                RequiredRole: string.IsNullOrWhiteSpace(c.RequiredRole) ? null : c.RequiredRole,
                Severity: c.Severity,
                Sequence: c.Sequence,
                Notes: c.Notes))
            .ToArray();

        var references = Input.References
            .Where(r => !string.IsNullOrWhiteSpace(r.SourceName))
            .Select(r => new MasterDocumentReferenceInput(
                SourceName: r.SourceName!,
                ReferenceType: string.IsNullOrWhiteSpace(r.ReferenceType) ? "External" : r.ReferenceType!,
                ReferenceUri: r.ReferenceUri,
                VerificationStatus: r.VerificationStatus,
                ValidThrough: r.ValidThrough,
                Notes: r.Notes,
                BacklinkCount: r.BacklinkCount,
                LinkMetadataJson: string.IsNullOrWhiteSpace(r.LinkMetadataJson) ? "{}" : r.LinkMetadataJson!))
            .ToArray();

        var relevance = Input.Relevance
            .Where(r => !string.IsNullOrWhiteSpace(r.TargetId) || !string.IsNullOrWhiteSpace(r.TargetDisplay))
            .Select(r => new MasterDocumentRelevanceInput(
                LinkType: string.IsNullOrWhiteSpace(r.LinkType) ? "Process" : r.LinkType!,
                TargetId: string.IsNullOrWhiteSpace(r.TargetId) ? Guid.NewGuid().ToString("N") : r.TargetId!,
                TargetDisplay: string.IsNullOrWhiteSpace(r.TargetDisplay) ? "Untitled" : r.TargetDisplay!,
                BacklinkCount: r.BacklinkCount,
                AccessScope: string.IsNullOrWhiteSpace(r.AccessScope) ? "Global" : r.AccessScope!,
                MetadataJson: string.IsNullOrWhiteSpace(r.MetadataJson) ? "{}" : r.MetadataJson!))
            .ToArray();

        var tags = string.IsNullOrWhiteSpace(Input.Tags)
            ? Array.Empty<string>()
            : Input.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var request = new MasterDocumentIngestionRequest(
            DocumentKey: Input.DocumentKey!,
            DocNumber: Input.DocNumber!,
            Title: Input.Title!,
            Type: Input.Type!,
            Owner: Input.Owner!,
            Department: Input.Department!,
            Location: Input.Location!,
            TrainingRequired: Input.TrainingRequired,
            ReviewCycleMonths: Input.ReviewCycleMonths,
            InitialVersionLabel: string.IsNullOrWhiteSpace(Input.InitialVersionLabel) ? "v1.0" : Input.InitialVersionLabel!,
            ChangeSummary: Input.ChangeSummary,
            InitialStage: Input.InitialStage,
            Checklist: checklist,
            References: references,
            Relevance: relevance,
            Tags: tags);

        var result = await _catalogService.IngestAsync(request, Input.File!, HttpContext.RequestAborted);
        StatusMessage = $"Document '{Input.Title}' ingested as {request.InitialVersionLabel}.";
        return RedirectToPage("Details", new { id = result.DocumentId });
    }

    public class InputModel
    {
        [Required]
        [Display(Name = "Document key")]
        public string? DocumentKey { get; set; }

        [Required]
        [Display(Name = "Document number")]
        public string? DocNumber { get; set; }

        [Required]
        [Display(Name = "Title")]
        public string? Title { get; set; }

        [Required]
        [Display(Name = "Type")]
        public string? Type { get; set; } = "SOP";

        [Required]
        [Display(Name = "Owner")]
        public string? Owner { get; set; }

        [Required]
        [Display(Name = "Department")]
        public string? Department { get; set; }

        [Required]
        [Display(Name = "Location")]
        public string? Location { get; set; }

        [Display(Name = "Training required")]
        public bool TrainingRequired { get; set; } = true;

        [Display(Name = "Review cycle (months)")]
        [Range(1, 60)]
        public int ReviewCycleMonths { get; set; } = 12;

        [Display(Name = "Initial stage")]
        public MasterDocumentWorkflowStage InitialStage { get; set; } = MasterDocumentWorkflowStage.Quarantine;

        [Display(Name = "Initial version label")]
        public string? InitialVersionLabel { get; set; } = "v1.0";

        [Display(Name = "Change summary")]
        [DataType(DataType.MultilineText)]
        public string? ChangeSummary { get; set; }

        [Display(Name = "Tags (comma separated)")]
        public string? Tags { get; set; }

        [Required]
        [Display(Name = "Primary file")]
        public IFormFile? File { get; set; }

        public List<ChecklistInputModel> Checklist { get; set; } = new();

        public List<ReferenceInputModel> References { get; set; } = new();

        public List<RelevanceInputModel> Relevance { get; set; } = new();
    }

    public class ChecklistInputModel
    {
        [Display(Name = "Checklist name")]
        public string? ChecklistName { get; set; }

        [Display(Name = "Category")]
        public string? Category { get; set; }

        [Display(Name = "Item")]
        public string? Item { get; set; }

        [Display(Name = "Mandatory")]
        public bool IsMandatory { get; set; }

        [Display(Name = "Role")]
        public string? RequiredRole { get; set; }

        [Display(Name = "Severity")]
        public MasterDocumentTaskSeverity Severity { get; set; } = MasterDocumentTaskSeverity.Medium;

        [Display(Name = "Sequence")]
        [Range(0, 100)]
        public int Sequence { get; set; } = 0;

        [Display(Name = "Notes")]
        public string? Notes { get; set; }
    }

    public class ReferenceInputModel
    {
        [Display(Name = "Source name")]
        public string? SourceName { get; set; }

        [Display(Name = "Reference type")]
        public string? ReferenceType { get; set; }

        [Display(Name = "Reference URL")]
        public string? ReferenceUri { get; set; }

        [Display(Name = "Verification status")]
        public ReferenceVerificationStatus VerificationStatus { get; set; } = ReferenceVerificationStatus.Pending;

        [Display(Name = "Valid through")]
        [DataType(DataType.Date)]
        public DateOnly? ValidThrough { get; set; }

        [Display(Name = "Backlink count")]
        [Range(0, 999)]
        public int BacklinkCount { get; set; }

        [Display(Name = "Metadata (JSON)")]
        public string? LinkMetadataJson { get; set; }

        [Display(Name = "Notes")]
        public string? Notes { get; set; }
    }

    public class RelevanceInputModel
    {
        [Display(Name = "Link type")]
        public string? LinkType { get; set; }

        [Display(Name = "Target id")]
        public string? TargetId { get; set; }

        [Display(Name = "Display label")]
        public string? TargetDisplay { get; set; }

        [Display(Name = "Backlink count")]
        [Range(0, 999)]
        public int BacklinkCount { get; set; }

        [Display(Name = "Access scope")]
        public string? AccessScope { get; set; }

        [Display(Name = "Metadata (JSON)")]
        public string? MetadataJson { get; set; }
    }
}
