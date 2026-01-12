// Utility class for currency formatting operations
export class CurrencyFormatter {
  // Format a number as currency with proper symbol and decimals
  static formatCurrency(amount: number, currencyCode: string = 'USD'): string {
    const formatter = new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: currencyCode,
      minimumFractionDigits: 2,
      maximumFractionDigits: 2,
    })
    return formatter.format(amount)
  }

  // Get currency symbol for a given currency code
  static getCurrencySymbol(currencyCode: string): string {
    const symbols: { [key: string]: string } = {
      'USD': '$',
      'EUR': '€',
      'GBP': '£',
      'JPY': '¥',
      'CAD': 'C$',
      'AUD': 'A$',
    }
    return symbols[currencyCode] || currencyCode
  }

  /**
   * Parse currency string to number
   */
  static parseCurrency(value: string): number {
    // Remove currency symbols and whitespace, then parse as number
    const cleaned = value.replace(/[^\d.-]/g, '')
    return parseFloat(cleaned) || 0
  }

  // Format amount for display without symbol
  static formatAmount(amount: number, decimals: number = 2): string {
    return amount.toFixed(decimals)
  }
}
