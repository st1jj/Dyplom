namespace SDOPL.Core.Domain.Entities
{
    public class MedicalRecord
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = default!;
        public string Interview { get; set; } = default!;
        public string Examination { get; set; } = default!;
        public string Diagnosis { get; set; } = default!;
        public ICollection<MedicalScan> Scans { get; set; } = new List<MedicalScan>();
        public ICollection<DiseaseHistory> DiseaseHistories { get; set; } = new List<DiseaseHistory>();
        public ICollection<Allergy> Allergies { get; set; } = new List<Allergy>();
        public ICollection<MedicationHistory> Medications { get; set; } = new List<MedicationHistory>();
        public ICollection<ElectronicDocument> Documents { get; set; } = new List<ElectronicDocument>();
    }
}
