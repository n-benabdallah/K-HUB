namespace Hkn.Domain.Application.CoucheCompta.Entities;

public class QuittanceAssuranceEntity : QuittanceEntity
{
    public float CompagnieHT { get; set; }
    public float CompagnieTTC { get; set; }
    public float HokenCommission { get; set; }
    public float CourtierHonoraires { get; set; }
}