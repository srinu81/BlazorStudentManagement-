using CollegeManagement.Contracts.Fees;

namespace CollegeManagement.Blazor.Services;

public class FeeApi
{
    private readonly ApiClient _api;
    public FeeApi(ApiClient api) => _api = api;

    // Categories
    public Task<IReadOnlyList<FeeCategoryDto>> GetCategoriesAsync(bool activeOnly = false)
        => _api.GetAsync<IReadOnlyList<FeeCategoryDto>>($"api/fee-categories?activeOnly={activeOnly}");

    public Task<FeeCategoryDto> CreateCategoryAsync(CreateFeeCategoryRequest request)
        => _api.PostAsync<FeeCategoryDto>("api/fee-categories", request);

    public Task<FeeCategoryDto> UpdateCategoryAsync(Guid id, UpdateFeeCategoryRequest request)
        => _api.PutAsync<FeeCategoryDto>($"api/fee-categories/{id}", request);

    public Task DeleteCategoryAsync(Guid id) => _api.DeleteAsync($"api/fee-categories/{id}");

    // Course fee structure
    public Task<IReadOnlyList<CourseFeeStructureLineDto>> GetCourseStructureAsync(Guid courseId)
        => _api.GetAsync<IReadOnlyList<CourseFeeStructureLineDto>>($"api/courses/{courseId}/fee-structure");

    public Task<CourseFeeStructureLineDto> SetCourseStructureAsync(Guid courseId, SetCourseFeeStructureRequest request)
        => _api.PutAsync<CourseFeeStructureLineDto>($"api/courses/{courseId}/fee-structure", request);

    // Student fees
    public Task<StudentFeeSummaryDto> GetStudentFeesAsync(Guid studentId, string? academicYear = null)
        => _api.GetAsync<StudentFeeSummaryDto>(
            $"api/students/{studentId}/fees?academicYear={Uri.EscapeDataString(academicYear ?? "")}");

    public Task<FeeAssignmentDto> AssignAsync(AssignFeeRequest request)
        => _api.PostAsync<FeeAssignmentDto>("api/fees/assign", request);

    public Task<IReadOnlyList<FeeAssignmentDto>> AssignFromCourseAsync(AssignFeesFromCourseRequest request)
        => _api.PostAsync<IReadOnlyList<FeeAssignmentDto>>("api/fees/assign-from-course", request);

    public Task<FeeAssignmentDto> WaiveAsync(Guid assignmentId, bool isWaived)
        => _api.PostAsync<FeeAssignmentDto>($"api/fees/assignments/{assignmentId}/waive?isWaived={isWaived}", new { });

    // Payments & receipts
    public Task<PaymentDto> RecordPaymentAsync(RecordPaymentRequest request)
        => _api.PostAsync<PaymentDto>("api/fees/payments", request);

    public Task<IReadOnlyList<PaymentDto>> GetPaymentsAsync(Guid assignmentId)
        => _api.GetAsync<IReadOnlyList<PaymentDto>>($"api/fees/assignments/{assignmentId}/payments");

    public Task<ReceiptDto> GetReceiptAsync(Guid receiptId)
        => _api.GetAsync<ReceiptDto>($"api/fees/receipts/{receiptId}");
}
