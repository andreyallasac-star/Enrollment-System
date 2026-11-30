using BusinessLogic.Repository;
using Model;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace BusinessLogic.Controller
{
    public class StudentController
    {
        private readonly StudentRepository _studentRepo = new StudentRepository();

        public List<Student> GetAllStudents()
        {
            try { return _studentRepo.GetAllStudents(); }
            catch { return new List<Student>(); }
        }

        public Student GetStudentById(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId)) return null;
            try { return _studentRepo.GetStudentById(studentId); }
            catch { return null; }
        }

        private string ValidateNameField(string value, string fieldLabel, bool required)
        {
            if (string.IsNullOrWhiteSpace(value))
                return required ? $"{fieldLabel} is required." : null;

            if (!Regex.IsMatch(value.Trim(), @"^[\p{L}\s\.\-']+$"))
                return $"{fieldLabel} must contain letters only (no numbers or special characters).";

            return null;
        }

        private string ValidateDateOfBirth(DateTime dob)
        {
            if (dob.Date > DateTime.Today)
                return "Date of Birth cannot be in the future.";

            if (dob.Year >= 2015)
                return "Invalid Date of Birth for Junior High School.";

            int age = DateTime.Today.Year - dob.Year;
            if (dob.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 10 || dob.Year < 1920)
                return $"Invalid Date of Birth (age: {age}). Student must be at least 10 years old and born in 1920 or later.";

            return null;
        }

        private string ValidateGuardian(Student s)
        {
            if (string.IsNullOrWhiteSpace(s.GuardianRelationship))
                return "Guardian Relationship is required.";

            string gNameErr = ValidateNameField(s.GuardianFirstName, "Guardian First Name", true)
                ?? ValidateNameField(s.GuardianMiddleName, "Guardian Middle Name", false)
                ?? ValidateNameField(s.GuardianLastName, "Guardian Last Name", true);
            if (gNameErr != null) return gNameErr;

            if (string.IsNullOrWhiteSpace(s.GuardianGender))
                return "Guardian Gender is required.";

            if (string.IsNullOrWhiteSpace(s.GuardianContact))
                return "Guardian Contact Number is required.";

            if (!Regex.IsMatch(s.GuardianContact.Trim(), @"^[\d\s\-\+\(\)]{7,20}$"))
                return "Guardian Contact Number must contain valid phone digits (7 to 20 characters).";

            string rel = s.GuardianRelationship.Trim();
            string gen = s.GuardianGender.Trim();

            if ((rel == "Mother" || rel == "Grandmother" || rel == "Aunt" || rel == "Sister") && gen != "Female")
                return $"Guardian Gender must be Female for relationship '{rel}'.";

            if ((rel == "Father" || rel == "Grandfather" || rel == "Uncle" || rel == "Brother") && gen != "Male")
                return $"Guardian Gender must be Male for relationship '{rel}'.";

            return null;
        }

        public string CreateStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.StudentId)) return "Student ID is required.";
            student.StudentId = student.StudentId.Trim();
            if (student.StudentId.Length > 20) return "Student ID cannot exceed 20 characters.";

            if (string.IsNullOrWhiteSpace(student.LRN)) return "LRN is required.";
            student.LRN = student.LRN.Trim();
            if (!Regex.IsMatch(student.LRN, @"^\d{12}$"))
                return "LRN must be exactly 12 digits (e.g. 107823000001).";

            string nameErr = ValidateNameField(student.FirstName, "Student First Name", true)
                ?? ValidateNameField(student.MiddleName, "Student Middle Name", false)
                ?? ValidateNameField(student.LastName, "Student Last Name", true);
            if (nameErr != null) return nameErr;

            if (string.IsNullOrWhiteSpace(student.Gender))
                return "Please select the student's Gender.";

            string dobErr = ValidateDateOfBirth(student.DateOfBirth);
            if (dobErr != null) return dobErr;

            if (string.IsNullOrWhiteSpace(student.StudentType))
                return "Please select a Student Type (New, Old, or Transferee).";

            string guardErr = ValidateGuardian(student);
            if (guardErr != null) return guardErr;

            try
            {
                if (_studentRepo.GetStudentById(student.StudentId) != null)
                    return $"Student ID '{student.StudentId}' already exists. Click Update to edit this student.";

                if (_studentRepo.LrnExists(student.LRN))
                    return $"LRN '{student.LRN}' is already registered to another student.";

                return _studentRepo.CreateStudent(student) ? "Success" : "Failed to create student.";
            }
            catch (Exception ex)
            {
                return "Database error while creating student: " + ex.Message;
            }
        }

        public string UpdateStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.StudentId)) return "Please select a student to update.";

            if (string.IsNullOrWhiteSpace(student.LRN)) return "LRN is required.";
            student.LRN = student.LRN.Trim();
            if (!Regex.IsMatch(student.LRN, @"^\d{12}$"))
                return "LRN must be exactly 12 digits (e.g. 107823000001).";

            string nameErr = ValidateNameField(student.FirstName, "Student First Name", true)
                ?? ValidateNameField(student.MiddleName, "Student Middle Name", false)
                ?? ValidateNameField(student.LastName, "Student Last Name", true);
            if (nameErr != null) return nameErr;

            if (string.IsNullOrWhiteSpace(student.Gender))
                return "Please select the student's Gender.";

            string dobErr = ValidateDateOfBirth(student.DateOfBirth);
            if (dobErr != null) return dobErr;

            if (string.IsNullOrWhiteSpace(student.StudentType))
                return "Please select a Student Type (New, Old, or Transferee).";

            string guardErr = ValidateGuardian(student);
            if (guardErr != null) return guardErr;

            try
            {
                if (_studentRepo.LrnExists(student.LRN, student.StudentId))
                    return $"LRN '{student.LRN}' is already registered to another student.";

                return _studentRepo.UpdateStudent(student) ? "Success" : "Failed to update student.";
            }
            catch (Exception ex)
            {
                return "Database error while updating student: " + ex.Message;
            }
        }

        public string DeactivateStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId)) return "Please select a student to deactivate.";
            try { return _studentRepo.DeactivateStudent(studentId) ? "Success" : "Failed to deactivate student."; }
            catch (Exception ex) { return "Database error while deactivating student: " + ex.Message; }
        }

        public string ActivateStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId)) return "No valid student ID selected.";
            try { return _studentRepo.ActivateStudent(studentId) ? "Success" : "Failed to activate student."; }
            catch (Exception ex) { return "Database error while activating student: " + ex.Message; }
        }

        public string GetNextStudentId()
        {
            try { return _studentRepo.GenerateNextStudentId(); }
            catch { return $"{DateTime.Now.Year}-0001"; }
        }
    }
}