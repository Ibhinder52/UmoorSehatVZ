using Microsoft.EntityFrameworkCore;
using UmoorSehat.Models;

namespace UmoorSehat.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (!await db.Doctors.AnyAsync())
        {
            db.Doctors.AddRange(
                new Doctor
                {
                    FullName = "Dr. Juzer Bhai Lokhandwala",
                    Specialization = "General Physician",
                    PhoneNumber = "+91 98201 11223",
                    WhatsAppNumber = "919820111223",
                    VisitSchedule = "Mon, Wed, Fri (Weekly Thrice) • 10:00 AM - 1:00 PM",
                    ClinicLocation = "Umoor Sehhat Markaz Clinic",
                    Notes = "Weekly thrice regular OPD visits",
                    ShowInDirectory = true,
                    IsActive = true
                },
                new Doctor
                {
                    FullName = "Dr. Tasneem Ben Electricwala",
                    Specialization = "Family Medicine & Women's Health",
                    PhoneNumber = "+91 98204 55667",
                    WhatsAppNumber = "919820455667",
                    VisitSchedule = "Mon, Wed, Fri (Weekly Thrice) • 4:30 PM - 7:00 PM",
                    ClinicLocation = "Umoor Sehhat Markaz Clinic",
                    Notes = "Available for revisit follow-ups and preventive camps",
                    ShowInDirectory = true,
                    IsActive = true
                },
                new Doctor
                {
                    FullName = "Dr. Murtaza Bhai Saifee",
                    Specialization = "Cardiology & Diabetology",
                    PhoneNumber = "+91 98192 33445",
                    WhatsAppNumber = "919819233445",
                    VisitSchedule = "On-Call & Umoor Sehhat Camps",
                    ClinicLocation = "Saifee Medical Centre",
                    Notes = "Emergency cardiac & sugar consultation",
                    ShowInDirectory = true,
                    IsActive = true
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MedicalIssues.AnyAsync())
        {
            db.MedicalIssues.AddRange(
                new MedicalIssue { Name = "Viral Fever", Category = "General", SeverityLevel = "Moderate", Description = "Fever, body ache, fatigue" },
                new MedicalIssue { Name = "Cough & Cold", Category = "Respiratory", SeverityLevel = "Low", Description = "Upper respiratory symptoms, throat irritation" },
                new MedicalIssue { Name = "Hypertension (High BP)", Category = "Chronic", SeverityLevel = "High", Description = "Blood pressure monitoring and medication review" },
                new MedicalIssue { Name = "Diabetes (Sugar)", Category = "Chronic", SeverityLevel = "High", Description = "Fasting/PP blood glucose management" },
                new MedicalIssue { Name = "Gastric / Acidity", Category = "General", SeverityLevel = "Low", Description = "Indigestion, acid reflux, abdominal discomfort" },
                new MedicalIssue { Name = "Joint & Knee Pain", Category = "Orthopedic", SeverityLevel = "Moderate", Description = "Arthritis, backache, musculoskeletal pain" },
                new MedicalIssue { Name = "Eye Checkup / Vision", Category = "Eye", SeverityLevel = "Low", Description = "Refraction, cataract screening, dry eyes" },
                new MedicalIssue { Name = "Dental Checkup", Category = "Dental", SeverityLevel = "Low", Description = "Toothache, scaling, oral hygiene" },
                new MedicalIssue { Name = "Skin Allergy / Rash", Category = "Dermatology", SeverityLevel = "Low", Description = "Dermatitis, itching, fungal infection" },
                new MedicalIssue { Name = "General Weakness / Anemia", Category = "General", SeverityLevel = "Moderate", Description = "Low hemoglobin, nutritional deficiency" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.EmergencyContacts.AnyAsync())
        {
            db.EmergencyContacts.AddRange(
                new EmergencyContact
                {
                    Title = "Markaz Emergency Ambulance",
                    Category = "Ambulance",
                    PhoneNumber = "108",
                    AlternatePhone = "+91 98200 10800",
                    Availability = "24x7",
                    Address = "Jamaat Khana Ambulance Bay",
                    Notes = "Oxygen & basic life support available",
                    DisplayOrder = 1
                },
                new EmergencyContact
                {
                    Title = "Saifee Hospital Emergency Casualty",
                    Category = "Hospital",
                    PhoneNumber = "+91 22 6757 0111",
                    AlternatePhone = "+91 22 6757 0100",
                    Availability = "24x7",
                    Address = "Charni Road, Mumbai",
                    Notes = "24-hour emergency & trauma care",
                    DisplayOrder = 2
                },
                new EmergencyContact
                {
                    Title = "Umoor Sehhat Coordinator Desk",
                    Category = "Coordinator",
                    PhoneNumber = "+91 98205 78652",
                    Availability = "8:00 AM - 10:00 PM",
                    Address = "Umoor Sehhat Office",
                    Notes = "For doctor visit scheduling, medical aid & event support",
                    DisplayOrder = 3
                },
                new EmergencyContact
                {
                    Title = "24x7 Community Blood Bank",
                    Category = "Blood Bank",
                    PhoneNumber = "+91 98211 44556",
                    Availability = "24x7",
                    Address = "Near Central Medical Hall",
                    Notes = "Keep ITS number ready for urgent blood requests",
                    DisplayOrder = 4
                },
                new EmergencyContact
                {
                    Title = "Sehhat Night Pharmacy",
                    Category = "Pharmacy",
                    PhoneNumber = "+91 98209 88776",
                    Availability = "24x7",
                    Address = "Main Bazaar Road",
                    Notes = "Home delivery for senior citizens",
                    DisplayOrder = 5
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Patients.AnyAsync())
        {
            db.Patients.AddRange(
                new Patient
                {
                    FullName = "Mustafa Bhai Poonawala",
                    ItsNumber = "30451278",
                    Age = 54,
                    Gender = "Male",
                    PhoneNumber = "9820112233",
                    BloodGroup = "B+",
                    Address = "Saifee Mohalla",
                    MedicalHistory = "Type 2 Diabetes, Mild Hypertension"
                },
                new Patient
                {
                    FullName = "Fatema Ben Kachwala",
                    ItsNumber = "40562389",
                    Age = 42,
                    Gender = "Female",
                    PhoneNumber = "9820223344",
                    BloodGroup = "O+",
                    Address = "Burhani Park",
                    MedicalHistory = "Seasonal Asthma"
                },
                new Patient
                {
                    FullName = "Huzaifa Bhai Tinwala",
                    ItsNumber = "50673490",
                    Age = 29,
                    Gender = "Male",
                    PhoneNumber = "9820334455",
                    BloodGroup = "A+",
                    Address = "Taheri Colony"
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.UmoorEvents.AnyAsync())
        {
            var leadDoc = await db.Doctors.FirstOrDefaultAsync();
            var campEvent = new UmoorEvent
            {
                EventName = "Mega Health & Blood Pressure Screening Camp",
                EventDate = DateTime.Today.AddDays(3),
                Location = "Jamaat Khana Community Hall",
                Description = "Free BP, Blood Sugar, BMI, and Doctor Consultation for all Mumineen.",
                LeadDoctorId = leadDoc?.Id,
                Status = "Upcoming",
                IsActive = true,
                CustomFields = new List<EventCustomField>
                {
                    new EventCustomField { FieldLabel = "Blood Pressure (mmHg)", FieldType = "Text", SortOrder = 1 },
                    new EventCustomField { FieldLabel = "Random Sugar (mg/dL)", FieldType = "Number", SortOrder = 2 },
                    new EventCustomField { FieldLabel = "Weight (kg)", FieldType = "Number", SortOrder = 3 }
                }
            };

            var eyeEvent = new UmoorEvent
            {
                EventName = "Annual Eye & Dental Checkup Drive",
                EventDate = DateTime.Today.AddDays(10),
                Location = "Umoor Sehhat Markaz",
                Description = "Vision screening, cataract checkup, and dental hygiene consultation.",
                LeadDoctorId = leadDoc?.Id,
                Status = "Upcoming",
                IsActive = true,
                CustomFields = new List<EventCustomField>
                {
                    new EventCustomField { FieldLabel = "Spectacles Required", FieldType = "YesNo", SortOrder = 1 },
                    new EventCustomField { FieldLabel = "Dental Follow-up", FieldType = "YesNo", SortOrder = 2 }
                }
            };

            db.UmoorEvents.AddRange(campEvent, eyeEvent);
            await db.SaveChangesAsync();
        }

        if (!await db.DoctorVisits.AnyAsync())
        {
            var doc = await db.Doctors.FirstOrDefaultAsync();
            var patient1 = await db.Patients.FirstOrDefaultAsync(p => p.ItsNumber == "30451278");
            var patient2 = await db.Patients.FirstOrDefaultAsync(p => p.ItsNumber == "40562389");
            var bpIssue = await db.MedicalIssues.FirstOrDefaultAsync(m => m.Name.Contains("Hypertension"));
            var feverIssue = await db.MedicalIssues.FirstOrDefaultAsync(m => m.Name.Contains("Fever"));

            db.DoctorVisits.AddRange(
                new DoctorVisit
                {
                    VisitDate = DateTime.Today.AddDays(-5),
                    DoctorId = doc?.Id,
                    PatientId = patient1?.Id,
                    PatientName = patient1?.FullName ?? "Mustafa Bhai Poonawala",
                    ItsNumber = patient1?.ItsNumber ?? "30451278",
                    Age = patient1?.Age ?? 54,
                    PhoneNumber = patient1?.PhoneNumber ?? "9820112233",
                    MedicalIssueId = bpIssue?.Id,
                    BimariText = bpIssue?.Name ?? "Hypertension (High BP)",
                    Remarks = "BP 145/90. Advised low salt diet and continue morning tablet. Review in 1 week.",
                    RevisitRequired = true,
                    RevisitDate = DateTime.Today.AddDays(2),
                    ReminderSent = false
                },
                new DoctorVisit
                {
                    VisitDate = DateTime.Today.AddDays(-2),
                    DoctorId = doc?.Id,
                    PatientId = patient2?.Id,
                    PatientName = patient2?.FullName ?? "Fatema Ben Kachwala",
                    ItsNumber = patient2?.ItsNumber ?? "40562389",
                    Age = patient2?.Age ?? 42,
                    PhoneNumber = patient2?.PhoneNumber ?? "9820223344",
                    MedicalIssueId = feverIssue?.Id,
                    BimariText = feverIssue?.Name ?? "Viral Fever",
                    Remarks = "Mild fever 100.2 F, prescribed paracetamol & hydration. Revisit if fever persists.",
                    RevisitRequired = true,
                    RevisitDate = DateTime.Today,
                    ReminderSent = false
                }
            );
            await db.SaveChangesAsync();
        }
    }
}
