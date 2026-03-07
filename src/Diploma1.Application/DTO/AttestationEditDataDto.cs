namespace Diploma1.Application.DTO;

public class AttestationEditDataDto
{
    public AttestationDto Attestation { get; set; } = new();
    public List<EmployeeDto> Employees { get; set; } = new();
    public List<EmployeeDto> Engineers { get; set; } = new();
}
