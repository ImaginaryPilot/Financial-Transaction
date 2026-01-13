<template>
  <div class="filter-panel">
    <div class="filter-header">
      <h3>🔍 Search & Filter Merchants</h3>
      <button @click="handleReset" class="btn-reset">Reset All Filters</button>
    </div>

    <form @submit.prevent="handleApply" class="filter-form">
      <!-- Raw Merchant ID Filter -->
      <NumericFilter 
        label="Raw Merchant ID"
        field-name="rawId"
        :model-value="filters.rawId ?? ''"
        input-type="number"
        placeholder="Enter raw merchant ID"
        :min="0"
        @update:model-value="filters.rawId = $event === '' ? undefined : Number($event)"
      />

      <!-- City Filter -->
      <TextFilter 
        label="City"
        field-name="city"
        :model-value="filters.city ?? ''"
        placeholder="Enter city"
        @update:model-value="filters.city = $event === '' ? undefined : $event"
      />

      <!-- State Filter -->
      <TextFilter 
        label="State"
        field-name="state"
        :model-value="filters.state ?? ''"
        placeholder="Enter state"
        @update:model-value="filters.state = $event === '' ? undefined : $event"
      />

      <!-- Zip Code Filter -->
      <NumericFilter 
        label="Zip Code"
        field-name="zip"
        :model-value="filters.zip ?? ''"
        input-type="number"
        placeholder="Enter zip code"
        :min="0"
        @update:model-value="filters.zip = $event === '' ? undefined : Number($event)"
      />

      <!-- MCC Filter -->
      <NumericFilter 
        label="MCC (Merchant Category Code)"
        field-name="mcc"
        :model-value="filters.mcc ?? ''"
        input-type="number"
        placeholder="Enter MCC"
        :min="0"
        :max="9999"
        @update:model-value="filters.mcc = $event === '' ? undefined : Number($event)"
      />

      <div class="button-group">
        <button type="submit" class="btn-apply" :disabled="loading">
          {{ loading ? 'Applying...' : 'Apply Filters' }}
        </button>
      </div>
    </form>

    <!-- Active Filters Display -->
    <ActiveFiltersBadge :active-filter-count="activeFilterCount">
      <FilterTag 
        v-if="filters.rawId !== undefined && filters.rawId !== null"
        :label="`Raw ID: ${filters.rawId}`"
        @clear="clearFilter('rawId')"
      />
      <FilterTag 
        v-if="filters.city"
        :label="`City: ${filters.city}`"
        @clear="clearFilter('city')"
      />
      <FilterTag 
        v-if="filters.state"
        :label="`State: ${filters.state}`"
        @clear="clearFilter('state')"
      />
      <FilterTag 
        v-if="filters.zip"
        :label="`Zip: ${filters.zip}`"
        @clear="clearFilter('zip')"
      />
      <FilterTag 
        v-if="filters.mcc"
        :label="`MCC: ${filters.mcc}`"
        @clear="clearFilter('mcc')"
      />
    </ActiveFiltersBadge>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import NumericFilter from '../filters/NumericFilter.vue'
import TextFilter from '../filters/TextFilter.vue'
import ActiveFiltersBadge from '../filters/ActiveFiltersBadge.vue'
import FilterTag from '../filters/FilterTag.vue'
import type { MerchantQuery } from '@/types/MerchantQuery'

interface Props {
  loading?: boolean
}

defineProps<Props>()

const emit = defineEmits<{
  apply: [filters: Partial<MerchantQuery>]
  reset: []
}>()

const filters = ref<Partial<MerchantQuery>>({
  rawId: undefined,
  city: undefined,
  state: undefined,
  zip: undefined,
  mcc: undefined
})

const activeFilterCount = computed(() => {
  return Object.values(filters.value).filter(v => v !== undefined && v !== null && v !== '').length
})

const handleApply = (): void => {
  // Filter out undefined values
  const appliedFilters: Partial<MerchantQuery> = {}
  Object.entries(filters.value).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      appliedFilters[key as keyof MerchantQuery] = value as any
    }
  })
  emit('apply', appliedFilters)
}

const handleReset = (): void => {
  filters.value = {
    rawId: undefined,
    city: undefined,
    state: undefined,
    zip: undefined,
    mcc: undefined
  }
  emit('reset')
}

const clearFilter = (key: keyof MerchantQuery): void => {
  filters.value[key] = undefined
}
</script>

<style scoped>
.filter-panel {
  background-color: #fafafa;
  border: 1px solid #ddd;
  border-radius: 6px;
  padding: 20px;
  margin-bottom: 20px;
}

.filter-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.filter-header h3 {
  margin: 0;
  font-size: 16px;
  color: #333;
}

.btn-reset {
  padding: 8px 16px;
  background-color: #f44336;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 13px;
  font-weight: 600;
  transition: background-color 0.2s ease;
}

.btn-reset:hover {
  background-color: #d32f2f;
}

.btn-reset:active {
  background-color: #c62828;
}

.filter-form {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 15px;
}

.button-group {
  grid-column: 1 / -1;
  display: flex;
  gap: 10px;
  margin-top: 10px;
}

.btn-apply {
  padding: 10px 20px;
  background-color: #2196f3;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  font-weight: 600;
  transition: background-color 0.2s ease;
}

.btn-apply:hover:not(:disabled) {
  background-color: #1976d2;
}

.btn-apply:active:not(:disabled) {
  background-color: #1565c0;
}

.btn-apply:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}
</style>
