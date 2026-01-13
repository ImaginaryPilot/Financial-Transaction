import { TransactionQuery } from '@/types/TransactionQuery'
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
    const isLocal = window.location.hostname === 'localhost'

    const apiBase = isLocal ? 'http://localhost:8080' : 'https://webeng.digital-lab.dev'
    
    const apiUrl = isLocal ? 'http://localhost:8080' : 'https://webeng.digital-lab.dev/?warpgate-target=Group%2030%20HTTP%20Backend'
    
    this.client = axios.create({
      baseURL: apiBase,
      headers: { 'Content-Type': 'application/json' },
      withCredentials: false,
      params: {
        'warpgate-ticket': '9b7bd0121dace33469528d404a869ae7433a6b7037d9f9595fa8face3',
        'warpgate-target': 'Group 30 HTTP Backend'
      },
      validateStatus: status => status >= 200 && status < 500
    })

    this.client.interceptors.request.use(config => {
      if (!isLocal) {
        config.params = {
          ...(config.params || {}),
          'warpgate-ticket':
            '9b7bd0121dace33469528d404a869ae7433a6b7037bdb3797d9f9595fa8face3',
          'warpgate-target':
            'Group 30 HTTP Backend',
        };
      }
      return config;
    });
  }

  // Get merchant by ID
  async getMerchant(id: number): Promise<Merchant> {
    const response = await this.client.get<Merchant>(`/merchants/${id}`)
    return response.data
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
    // Convert to backend's TransactionUpdate format
    const updateData = {
      date: transaction.date,
      clientId: transaction.clientId,
      cardId: transaction.cardId,
      amount: transaction.amount,
      useChip: transaction.useChip,
      errors: transaction.errors,
      merchantId: transaction.merchant?.id || 1 // Use merchant.id if available, default to 1
    }
    
    const response = await this.client.put<Transaction>(`/transactions/${id}`, updateData)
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

  // Delete transactions in bulk with optional year/month filters
  async bulkDeleteTransactions(clientId: number, year?: number, month?: number): Promise<{ deletedCount: number }> {
    const params: Record<string, any> = {
      ClientId: clientId,
    }
    if (year) params.Year = year
    if (month) params.Month = month

    const response = await this.client.delete<{ deletedCount: number }>('/transactions', { params })
    return response.data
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
  async listTransactions(query: TransactionQuery): Promise<TransactionListResponse> {
    // Convert page/pageSize to offset/limit format expected by backend
    
    // Build query parameters from filters
    const params: Record<string, any> = {
      Offset: query.offset ?? 0,
      Limit: query.limit ?? 20,
      ClientId: query.clientId,
      Year: query.year,
      PreviousYears: query.previousYears,
      Month: query.month,
      Day: query.day,
      City: query.city,
      CardId: query.cardId,
      MerchantId: query.merchantId
    }

    // Add ordering parameters if specified
    if (query.orderBy) {
      params['order-by'] = query.orderBy
    }
    if (query.orderDir) {
      params['order-dir'] = query.orderDir
    }

    if(params.offset === undefined) params.offset = 0
    if(params.limit === undefined) params.limit = 20
    
    try {
      // Call backend API
      const response = await this.client.get<Transaction[]>('/transactions', { params })
      return {
        data: response.data,
        page: Math.floor((params.offset ?? 0) / (params.limit?? 20)) + 1,
        pageSize: params.limit,
        total: response.data.length
      }
    } catch (error) {
      console.error('Failed to fetch transactions:', error)
      throw error
    }
  }

  // List merchants with pagination and optional filters
  async listMerchants(offset: number = 0, limit: number = 20, filters?: Record<string, any>): Promise<Merchant[]> {
    const params: Record<string, any> = {
      Offset: offset,
      Limit: limit,
      ...filters
    }

    try {
      const response = await this.client.get<Merchant[]>('/merchants', { params })
      return response.data
    } catch (error) {
      console.error('Failed to fetch merchants:', error)
      throw error
    }
  }
}

// Export single API client instance
export default new ApiClient()
