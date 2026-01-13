export interface TransactionQuery {
  clientId?: number | null
  year?: number | null
  previousYears?: number | null
  month?: number | null
  day?: number | null
  city?: string | null
  cardId?: number | null
  merchantId?: number | null
  offset?: number // pagination
  limit?: number  // pagination, required
  orderBy?: 'Date' | 'Amount' | 'ClientId' | 'CardId' | 'MerchantId' | null
  orderDir?: 'Asc' | 'Desc' | null
}
