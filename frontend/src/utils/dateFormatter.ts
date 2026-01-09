// Utility class for date formatting operations
export class DateFormatter {
  // Format date string to readable format
  static formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString()
  }

  // Format date to format YYYY-MM-DD
  static toISODate(date: Date): string {
    return date.toISOString().split('T')[0]
  }

  // Get array of years for selection (2010-2012)
  static getYearRange(startYear: number = 2010, endYear: number = 2012): number[] {
    return Array.from({ length: endYear - startYear + 1 }, (_, i) => startYear + i)
  }

  // Get array of month names
  static getMonths(): string[] {
    return [
      'January', 'February', 'March', 'April', 'May', 'June',
      'July', 'August', 'September', 'October', 'November', 'December'
    ]
  }

  // Get array of days (1-31)
  static getDays(): number[] {
    return Array.from({ length: 31 }, (_, i) => i + 1)
  }

  // Check if a year is a leap year
  static isLeapYear(year: number): boolean {
    return (year % 4 === 0 && year % 100 !== 0) || (year % 400 === 0)
  }

  // Get days in a specific month
  static getDaysInMonth(year: number, month: number): number {
    return new Date(year, month, 0).getDate()
  }
}