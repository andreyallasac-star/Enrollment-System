using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class SectionController
    {
        private readonly SectionRepository _sectionRepo = new SectionRepository();

        public List<Section> GetAllSections()
        {
            try { return _sectionRepo.GetAllSections(); }
            catch { return new List<Section>(); }
        }

        public List<string> GetDistinctSchoolYears()
        {
            try { return _sectionRepo.GetDistinctSchoolYears(); }
            catch { return new List<string>(); }
        }

        public string CreateSection(Section section)
        {
            if (string.IsNullOrWhiteSpace(section.SectionCode)) return "Section Code is required.";
            if (string.IsNullOrWhiteSpace(section.SectionName)) return "Section Name is required.";
            if (string.IsNullOrWhiteSpace(section.GradeLevel)) return "Please select a Grade Level.";
            if (string.IsNullOrWhiteSpace(section.SchoolYear)) return "School Year is required.";
            if (section.Capacity <= 0) return "Capacity must be greater than zero.";

            section.SectionCode = section.SectionCode.Trim();
            section.SectionName = section.SectionName.Trim();
            section.AdviserName = string.IsNullOrWhiteSpace(section.AdviserName) ? "TBA" : section.AdviserName.Trim();

            if (!Regex.IsMatch(section.AdviserName, @"^[\p{L}\s\.\-']+$"))
                return "Adviser Name must contain letters only (no numbers or special characters).";

            try
            {
                if (_sectionRepo.SectionCodeExists(section.SectionCode))
                    return $"Section Code '{section.SectionCode}' already exists. Please use a different code.";

                return _sectionRepo.CreateSection(section) ? "Success" : "Failed to create section.";
            }
            catch (Exception ex)
            {
                return "Database error while creating section: " + ex.Message;
            }
        }

        public string UpdateSection(Section section)
        {
            if (string.IsNullOrWhiteSpace(section.SectionCode)) return "Please select a section to update.";
            if (string.IsNullOrWhiteSpace(section.SectionName)) return "Section Name is required.";
            if (string.IsNullOrWhiteSpace(section.GradeLevel)) return "Please select a Grade Level.";
            if (string.IsNullOrWhiteSpace(section.SchoolYear)) return "School Year is required.";
            if (section.Capacity <= 0) return "Capacity must be greater than zero.";

            section.SectionName = section.SectionName.Trim();
            section.AdviserName = string.IsNullOrWhiteSpace(section.AdviserName) ? "TBA" : section.AdviserName.Trim();

            if (!Regex.IsMatch(section.AdviserName, @"^[\p{L}\s\.\-']+$"))
                return "Adviser Name must contain letters only (no numbers or special characters).";

            try
            {
                int occupants = _sectionRepo.GetActiveSectionOccupantCount(section.SectionCode);
                if (section.Capacity < occupants)
                    return $"Cannot lower capacity to {section.Capacity}: Section '{section.SectionCode}' currently has {occupants} active assessed/enrolled student(s).";

                var existing = _sectionRepo.GetAllSections().Find(s => s.SectionCode == section.SectionCode);
                if (existing != null && occupants > 0 && (existing.GradeLevel != section.GradeLevel || existing.SchoolYear != section.SchoolYear))
                    return $"Cannot change Grade Level or School Year of Section '{section.SectionCode}' because {occupants} student(s) are already assigned to it.";

                return _sectionRepo.UpdateSection(section) ? "Success" : "Failed to update section.";
            }
            catch (Exception ex)
            {
                return "Database error while updating section: " + ex.Message;
            }
        }

        public string DeactivateSection(string sectionCode)
        {
            if (string.IsNullOrWhiteSpace(sectionCode)) return "Please select a section to deactivate.";
            try
            {
                int occupants = _sectionRepo.GetActiveSectionOccupantCount(sectionCode);
                if (occupants > 0)
                    return $"Cannot deactivate Section '{sectionCode}': {occupants} active assessed/enrolled student(s) are currently assigned to it.";

                return _sectionRepo.DeactivateSection(sectionCode) ? "Success" : "Failed to deactivate section. It may already be Inactive.";
            }
            catch (Exception ex) { return "Database error while deactivating section: " + ex.Message; }
        }

        public string ActivateSection(string sectionCode)
        {
            if (string.IsNullOrWhiteSpace(sectionCode)) return "Section Code is required.";
            try { return _sectionRepo.ActivateSection(sectionCode) ? "Success" : "Failed to activate section. It may already be Active."; }
            catch (Exception ex) { return "Database error while activating section: " + ex.Message; }
        }
    }
}