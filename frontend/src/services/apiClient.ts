import axios, { AxiosInstance } from 'axios'

// Transaction data model
export interface Transaction {
  id: number
  date: string
  clientId: number
  cardId: number
  amount: number
  useChip: 'Swipe Transaction' | 'Online Transaction'
  merchant: Merchant
  errors?: string
}

// Merchant information model
export interface Merchant {
  id?: number
  rawMerchantId: number
  merchantCity: string
  merchantState?: string
  zip?: number
  mcc: number
}

// Response from transactions list endpoint
export interface TransactionListResponse {
  data: Transaction[]
  page?: number
  pageSize?: number
  total?: number
}

// City statistics response model
export interface CityStatsResponse {
  city: string
  average_amount: number
  month: number
  year: number
}

// State statistics response model
export interface StateStatsResponse {
  state: string
  total_amount: number
  day: number
  month: number
  year: number
}

// Top/bottom transactions response model
export interface TopBottomTransactionsResponse {
  data: Transaction[]
  type: 'top' | 'bottom'
  count: number
}

// API client for backend communication
class ApiClient {
  // Axios instance for making requests
  private client: AxiosInstance

  // Initialize API client with base URL and headers
  constructor() {
    this.client = axios.create({
      baseURL: 'http://localhost:3001',
      headers: {
        'Content-Type': 'application/json'
      }
    })
  }

  // Get transaction by ID
  async getTransaction(id: number): Promise<Transaction> {
    const response = await this.client.get<Transaction>(`/transactions/${id}`)
    return response.data
  }

  // Create new transaction
  async createTransaction(transaction: Omit<Transaction, 'id'>): Promise<Transaction> {
    const response = await this.client.post<Transaction>('/transactions', transaction)
    return response.data
  }

  // Update existing transaction by ID
  async updateTransaction(id: number, transaction: Partial<Transaction>): Promise<Transaction> {
    const response = await this.client.put<Transaction>(`/transactions/${id}`, transaction)
    return response.data
  }

  // Delete transaction by ID
  async deleteTransaction(id: number): Promise<void> {
    await this.client.delete(`/transactions/${id}`)
  }

  // Get transactions for specific client by month/year
  async getClientTransactions(
    clientId: number,
    month: number,
    year: number,
    format: 'json' | 'csv' = 'json'
  ): Promise<Transaction[] | string> {
    const response = await this.client.get(
      `/transactions/client/${clientId}`,
      {
        params: { month, year },
        headers: {
          'Accept': format === 'csv' ? 'text/csv' : 'application/json'
        }
      }
    )
    return response.data
  }

  // Delete all transactions for a specific client
  async deleteClientTransactions(clientId: number): Promise<void> {
    await this.client.delete(`/transactions/client/${clientId}`)
  }

  // Get city statistics for transactions
  async getCityStats(
    city: string,
    month: number,
    year: number,
    format: 'json' | 'csv' = 'json'
  ): Promise<CityStatsResponse[] | string> {
    const response = await this.client.get(
      `/transactions/stats/city`,
      {
        params: { city, month, year },
        headers: {
          'Accept': format === 'csv' ? 'text/csv' : 'application/json'
        }
      }
    )
    return response.data
  }

  // Get state statistics for transactions
  async getStateStats(
    state: string,
    month: number,
    batchSize: 10 | 20 | 50 | 100 = 10,
    format: 'json' | 'csv' = 'json'
  ): Promise<StateStatsResponse[] | string> {
    const response = await this.client.get(
      `/transactions/stats/state`,
      {
        params: { state, month, batchSize },
        headers: {
          'Accept': format === 'csv' ? 'text/csv' : 'application/json'
        }
      }
    )
    return response.data
  }

  // Get top or bottom N transactions by amount
  async getTopBottomTransactions(
    type: 'top' | 'bottom',
    n: number,
    year?: number,
    previousYears?: number,
    format: 'json' | 'csv' = 'json'
  ): Promise<TopBottomTransactionsResponse | string> {
    const params: Record<string, any> = { type, n }
    if (year) params.year = year
    if (previousYears) params.previousYears = previousYears

    const response = await this.client.get(
      `/transactions/top-bottom`,
      {
        params,
        headers: {
          'Accept': format === 'csv' ? 'text/csv' : 'application/json'
        }
      }
    )
    return response.data
  }

  // List transactions with pagination and optional filters
  async listTransactions(
    page: number = 1,
    pageSize: number = 20,
    filters?: {
      clientId?: number | null
      year?: number | null
      month?: number | null
      day?: number | null
      cardId?: number | null
      merchantId?: number | null
      hasErrors?: boolean | null
      isOnline?: boolean | null
      city?: string
      state?: string
      amountMin?: number | null
      amountMax?: number | null
      transactionType?: string
    }
  ): Promise<TransactionListResponse> {
    // MOCK MODE: Load from sample data file
    try {
      const response = await fetch('/sample-transactions.json')
      const sampleData: Transaction[] = await response.json()
      
      // Apply filters to sample data
      let filtered = sampleData
      
      if (filters) {
        if (filters.clientId != null) {
          filtered = filtered.filter(t => t.clientId === filters.clientId)
        }
        if (filters.year != null) {
          filtered = filtered.filter(t => new Date(t.date).getFullYear() === filters.year)
        }
        if (filters.month != null) {
          filtered = filtered.filter(t => new Date(t.date).getMonth() + 1 === filters.month)
        }
        if (filters.day != null) {
          filtered = filtered.filter(t => new Date(t.date).getDate() === filters.day)
        }
        if (filters.cardId != null) {
          filtered = filtered.filter(t => t.cardId === filters.cardId)
        }
        if (filters.city) {
          filtered = filtered.filter(t => t.merchant.merchantCity.toLowerCase().includes(filters.city.toLowerCase()))
        }
        if (filters.amountMin != null) {
          filtered = filtered.filter(t => t.amount >= filters.amountMin!)
        }
        if (filters.amountMax != null) {
          filtered = filtered.filter(t => t.amount <= filters.amountMax!)
        }
      }
      
      // Apply pagination
      const start = (page - 1) * pageSize
      const end = start + pageSize
      const paginatedData = filtered.slice(start, end)
      
      return {
        data: paginatedData,
        page,
        pageSize,
        total: filtered.length
      }
    } catch (error) {
      console.error('Failed to load sample data:', error)
      return { data: [] }
    }
  }
}

// Export single API client instance
export default new ApiClient()
