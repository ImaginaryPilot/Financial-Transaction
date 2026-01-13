<template>
    <section class="transaction-detail">
        <div class="transaction-card">
          <div class="card-row">
            <div class="card-field">
              <label>ID:</label>
              <span>{{ transaction.id }}</span>
            </div>
            <div class="card-field">
              <label>Date:</label>
              <span>{{ formatDate(transaction.date) }}</span>
            </div>
          </div>

          <div class="card-row">
            <div class="card-field">
              <label>Client ID:</label>
              <span>{{ transaction.clientId }}</span>
            </div>
            <div class="card-field">
              <label>Card ID:</label>
              <span>{{ transaction.cardId }}</span>
            </div>
          </div>

          <div class="card-row">
            <div class="card-field">
              <label>Amount:</label>
              <span>{{ formatAmount(transaction.amount) }}</span>
            </div>
            <div class="card-field">
              <label>Type:</label>
              <span>{{ transaction.useChip }}</span>
            </div>
          </div>

          <div class="card-row" v-if="transaction.merchant">
            <div class="card-field">
              <label>Merchant City:</label>
              <span>{{ transaction.merchant.merchantCity }}</span>
            </div>
            <div class="card-field">
              <label>Merchant State:</label>
              <span>{{ transaction.merchant.merchantState || 'N/A' }}</span>
            </div>
          </div>

          <div class="card-row" v-if="transaction.errors">
            <div class="card-field full-width">
              <label>Errors:</label>
              <span>{{ transaction.errors }}</span>
            </div>
          </div>
        </div>
    </section>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';

const isLocal = window.location.hostname === 'localhost'
const apiBase = isLocal
  ? 'http://localhost:3001'
  : 'https://webeng.digital-lab.dev'

const ticket = '9b7bd0121dace33469528d404a869ae7433a6b7037ddb3797d9f9595fa8face3'

const route = useRoute()
const router = useRouter()
const id = Number(route.params.id)

const transaction = ref<any>(null)
const loading = ref(true)

const fetchTransaction = async() => {
    try {
        const res = await fetch(`${apiBase}/transactions/${id}?warpgate-ticket=${ticket}`)
        if (!res.ok) {
        if (res.status === 404) {
            transaction.value = null
            setTimeout(() => router.push('/'), 400)
        } else {
            throw new Error('Failed to fetch transaction')
        }
        } else {
        transaction.value = await res.json()
        }
    }
    catch {
        transaction.value = null
        setTimeout(() => router.push('/'), 400)
    }
    finally {
        loading.value = false
    }
}


const formatDate = (dateString: string): string => {
  const date = new Date(dateString)
  return date.toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' })
}

const formatAmount = (amount: number): string => {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(amount)
}

onMounted(fetchTransaction)

</script>

<style scoped>
.transaction-detail {
  max-width: 800px;
  margin: 0 auto;
  padding: 40px 20px;
}

.transaction-detail h1 {
  text-align: center;
  margin-bottom: 30px;
  color: #333;
}

.transaction-card {
  background: #f9f9f9;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 20px;
}

.card-row {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 16px;
  margin-bottom: 16px;
}

.card-field {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.card-field.full-width {
  grid-column: 1 / -1;
}

.card-field label {
  font-weight: 600;
  color: #555;
  font-size: 13px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.card-field span {
  color: #333;
  font-size: 15px;
  word-break: break-word;
}
</style>