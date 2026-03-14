using System;

namespace ProgrammingAssignment4B
{
    public class PieceWorker : Employee
    {
        public double WagePerPiece { get; set; }
        public int NumberOfPieces { get; set; }

        public PieceWorker(int employeeNumber, string firstName, string lastName,
            double wagePerPiece, int numberOfPieces)
            : base(employeeNumber, firstName, lastName)
        {
            WagePerPiece = wagePerPiece;
            NumberOfPieces = numberOfPieces;
        }

        public override double CalculateWeeklyPay()
        {
            return WagePerPiece * NumberOfPieces;
        }

        public override string GetEmployeeType()
        {
            return "Piece Worker";
        }
    }
}