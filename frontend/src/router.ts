import { createRouter, createWebHistory } from 'vue-router'
import TransactionPage from './pages/TransactionPage.vue'
import AnalyticsPage from './pages/AnalyticsPage.vue'

export const router = createRouter({
    history: createWebHistory(),
    routes: [
        {path: '/', component: TransactionPage},
        {path: '/analytics', component: AnalyticsPage}
    ]
})