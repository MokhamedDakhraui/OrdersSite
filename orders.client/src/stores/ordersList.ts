import { listOrders, type OrderListItem, type PagedQuery } from '@/api/orders-service'
import { acceptHMRUpdate, defineStore } from 'pinia'

interface OrdersListState {
  total: number
  list: OrderListItem[]
  loading: boolean
}

export const useOrdersListStore = defineStore('orders-list', {
  state: (): OrdersListState => ({
    total: 0,
    list: [],
    loading: false,
  }),
  actions: {
    async getOrdersList(query: PagedQuery) {
      this.loading = true;

      try {
        const { data } = await listOrders(query)
        console.log(data)
        this.list = data.items;
        this.total = data.total;
      } catch (e) {
        console.error(e);
        alert(e);
      } finally {
        this.loading = false;
      }
    }
  }
})

import.meta.hot?.accept(acceptHMRUpdate(useOrdersListStore, import.meta.hot))
