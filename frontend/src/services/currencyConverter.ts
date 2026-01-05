import axios from 'axios'

// Exchange rate model
export interface ExchangeRate {
  from: string
  to: string
  rate: number
  lastUpdated: Date
}

// Exchange rate API response model
interface ExchangeRatesResponse {
  rates: Record<string, number>
  base: string
  date: string
}

// Currency conversion service with caching and fallback rates
class CurrencyConverter {
  // private _apiKey: string = import.meta.env.VITE_EXCHANGE_RATE_API_KEY || ''
  private baseUrl: string = 'https://api.exchangerate-api.com/v4/latest'
  private ratesCache: Map<string, ExchangeRate> = new Map()
  private cacheDuration: number = 3600000

  private mockRates: Record<string, number> = {
    'USD_EUR': 0.92,
    'USD_GBP': 0.79,
    'USD_JPY': 149.50,
    'USD_CAD': 1.32,
    'USD_AUD': 1.53,
    'USD_CHF': 0.88,
    'EUR_USD': 1.09,
    'GBP_USD': 1.27,
    'JPY_USD': 0.0067,
    'CAD_USD': 0.76,
    'AUD_USD': 0.65,
    'CHF_USD': 1.14
  }

  async convert(amount: number, fromCurrency: string, toCurrency: string): Promise<number> {
    if (fromCurrency === toCurrency) {
      return amount
    }

    const cacheKey = `${fromCurrency}_${toCurrency}`
    const rate = await this.getExchangeRate(fromCurrency, toCurrency, cacheKey)
    return amount * rate
  }

  formatCurrency(amount: number, currency: string = 'USD'): string {
    const currencySymbols: Record<string, string> = {
      USD: '$',
      EUR: '€',
      GBP: '£',
      JPY: '¥',
      CAD: 'C$',
      AUD: 'A$',
      CHF: 'CHF'
    }

    const symbol = currencySymbols[currency] || currency
    return `${symbol}${amount.toFixed(2)}`
  }

  getSupportedCurrencies(): string[] {
    return ['USD', 'EUR', 'GBP', 'JPY', 'CAD', 'AUD', 'CHF']
  }

  clearCache(): void {
    this.ratesCache.clear()
  }

  private async getExchangeRate(from: string, to: string, cacheKey: string): Promise<number> {
    const cached = this.ratesCache.get(cacheKey)
    if (cached && new Date().getTime() - cached.lastUpdated.getTime() < this.cacheDuration) {
      return cached.rate
    }

    try {
      const response = await axios.get<ExchangeRatesResponse>(`${this.baseUrl}/${from}`)
      const rate = response.data.rates[to]
      if (rate) {
        this.ratesCache.set(cacheKey, {
          from,
          to,
          rate,
          lastUpdated: new Date()
        })
        return rate
      }
    } catch (error) {
      console.warn(`Failed to fetch exchange rate, using mock rate for ${cacheKey}`)
    }

    const mockRate = this.mockRates[cacheKey]
    if (mockRate) {
      this.ratesCache.set(cacheKey, {
        from,
        to,
        rate: mockRate,
        lastUpdated: new Date()
      })
      return mockRate
    }
    return 1
  }
}

export default new CurrencyConverter()
