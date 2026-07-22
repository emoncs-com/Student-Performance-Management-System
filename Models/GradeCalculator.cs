using System;

namespace StudentPerformanceManagementSystem.Models
{
    public class GradeCalculator
    {
        // Weight Distribution
        private const double MID_WEIGHT = 25.0;
        private const double FINAL_WEIGHT = 50.0;
        private const double CLASS_TEST_WEIGHT = 10.0;
        private const double ASSIGNMENT_WEIGHT = 10.0;
        private const double ATTENDANCE_WEIGHT = 5.0;

        // Generic Weight Conversion
        private double ConvertToWeight(double obtainedMarks, double weight)
        {
            return (obtainedMarks * weight) / 100.0;
        }

        // Calculate Total (Out of 100)
        public double CalculateTotal(
            double midMarks,
            double finalMarks,
            double classTestMarks,
            double assignmentMarks,
            double attendanceMarks)
        {
            double total =
                ConvertToWeight(midMarks, MID_WEIGHT) +
                ConvertToWeight(finalMarks, FINAL_WEIGHT) +
                ConvertToWeight(classTestMarks, CLASS_TEST_WEIGHT) +
                ConvertToWeight(assignmentMarks, ASSIGNMENT_WEIGHT) +
                ConvertToWeight(attendanceMarks, ATTENDANCE_WEIGHT);

            return Math.Round(total, 2);
        }

        // Calculate Grade
        public string CalculateGrade(double total)
        {
            if (total >= 80) return "A+";
            if (total >= 75) return "A";
            if (total >= 70) return "A-";
            if (total >= 65) return "B+";
            if (total >= 60) return "B";
            if (total >= 55) return "B-";
            if (total >= 50) return "C+";
            if (total >= 45) return "C";
            if (total >= 40) return "D";

            return "F";
        }

        // Pass / Fail
        public string GetPassFail(double total)
        {
            return total >= 40 ? "Pass" : "Fail";
        }

        // Risk Alert
        public bool IsAtRisk(double total)
        {
            return total < 40;
        }

        // Marks Needed to Reach Target
        public double CalculateTargetMarks(double currentTotal, double targetTotal)
        {
            if (currentTotal >= targetTotal)
                return 0;

            return Math.Round(targetTotal - currentTotal, 2);
        }
    }
}