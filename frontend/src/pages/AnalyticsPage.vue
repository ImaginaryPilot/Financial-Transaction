<template>
  <div>
    <h2>Analytics</h2>

    <div v-if="loading">Loading...</div>

    <div v-else class="stats">
      <p><strong>Total transactions:</strong> {{ totalCount }}</p>
      <p><strong>Total amount:</strong> {{ totalAmount }}</p>
      <p><strong>Online transactions:</strong> {{ onlineCount }}</p>
      <p><strong>Swipe transactions:</strong> {{ swipeCount }}</p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'

const loading = ref(true)
const totalCount = ref(0)
const totalAmount = ref(0)
const onlineCount = ref(0)
const swipeCount = ref(0)

onMounted(async () => {
  const res = await fetch('http://localhost:3001/transactions')
  const data = await res.json()

  totalCount.value = data.length
  totalAmount.value = data.reduce((s: number, t: any) => s + t.amount, 0)
  onlineCount.value = data.filter((t: any) => t.useChip === 'Online Transaction').length
  swipeCount.value = data.filter((t: any) => t.useChip === 'Swipe Transaction').length

  loading.value = false
})
</script>
