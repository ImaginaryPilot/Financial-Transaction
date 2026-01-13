<template>
    <section class="transaction-detail">
        <h1>Transaction #{{ id }}</h1>

        <div v-if="loading">Loading...</div>

        <div v-else-if="transaction" class="detail-card">
            <p><strong>Date:</strong> {{ formatDate(transaction.date) }}</p>
            <p><strong>Amount:</strong> ${{ transaction.amount.toFixed(2) }}</p>
            <p><strong>Client ID:</strong> {{ transaction.clientId }}</p>
            <p><strong>Card ID:</strong> {{ transaction.cardId }}</p>
            <p><strong>Type:</strong> {{ transaction.useChip }}</p>
            <p><strong>Errors:</strong> {{ transaction.errors || 'None' }}</p>

            <h3>Merchant</h3>
            <p><strong>City:</strong> {{ transaction.merchant.merchantCity }}</p>
            <p><strong>State:</strong> {{ transaction.merchant.merchantState ?? '—' }}</p>
            <p><strong>MCC:</strong> {{ transaction.merchant.mcc }}</p>
        </div>

        <div v-else>Transaction not found</div>
    </section>
</template>

<script setup lang="ts">
import { DateFormatter } from '@/utils/dateFormatter';
import { onMounted, ref } from 'vue';
import { useRoute } from 'vue-router';


const route = useRoute()
const id = Number(route.params.id)

const transaction = ref<any>(null)
const loading = ref(true)

const fetchTransaction = async() => {
    try {
        const res = await fetch(`http://localhost:3001/transactions/${id}`)
        if (!res.ok) throw new Error()
        transaction.value = await res.json()
    }
    catch {
        transaction.value = null
    }
    finally {
        loading.value = false
    }
}

const formatDate = (date: string) => DateFormatter.formatDate(date)

onMounted(fetchTransaction)

</script>