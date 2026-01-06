import axios, { AxiosInstance } from 'axios'

// Transaction data model
export interface Transaction {
  id: number
  date: string
  client_id: number
  card_id: number
  amount: number
  use_chip: 'Swipe Transaction' | 'Online Transaction'
  merchant: Merchant
  errors?: string
}

// Merchant information model
export interface Merchant {
  id?: number
  raw_merchant_id: number
  merchant_city: string
  merchant_state?: string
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
    const params: Record<string, any> = {
      Limit: Math.max(1, pageSize),
      Offset: Math.max(0, (page - 1) * pageSize)
    }
    
    // Add filter parameters if provided
    if (filters) {
      if (filters.clientId != null) params.ClientId = filters.clientId         // <-- PascalCase
      if (filters.year != null) params.Year = filters.year
      if (filters.month != null) params.Month = filters.month
      if (filters.day != null) params.Day = filters.day
      if (filters.cardId != null) params.CardId = filters.cardId
      if (filters.merchantId != null) params.MerchantId = filters.merchantId
      if (filters.hasErrors != null) params.HasErrors = filters.hasErrors
      if (filters.isOnline != null) params.IsOnline = filters.isOnline
      if (filters.city) params.City = filters.city
      if (filters.state) params.State = filters.state
      if (filters.amountMin != null) params.AmountMin = filters.amountMin
      if (filters.amountMax != null) params.AmountMax = filters.amountMax
      if (filters.transactionType) params.UseChip = filters.transactionType  // <-- must match backend
    }

    const response = await this.client.get<TransactionListResponse>('/transactions', {
      params,
      headers: {
        'Cache-Control': 'no-cache',
        'Pragma': 'no-cache',
      }
    })
    return response.data
  }
}

// Export single API client instance
export default new ApiClient()
