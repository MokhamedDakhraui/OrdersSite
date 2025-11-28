<script lang="ts" setup>
import { type OrderListItem } from '@/api/orders-service'
import OrderDetails from '@/components/OrderDetails.vue'
import { useOrdersListStore } from '@/stores/ordersList'
import { toFormattedDate, toFormattedDateTime } from '@/utils'
import {} from '@mdi/js'
import { ref, watch } from 'vue'
import { useRoute, useRouter, type LocationQueryValue } from 'vue-router'

function normalizeNumber(
  value: LocationQueryValue | LocationQueryValue[] | undefined,
  defaultNumber: number,
) {
  const number = Number(value)
  return Number.isInteger(number) && number > 0 ? number : defaultNumber
}

function onRowClick(_: MouseEvent, row: { item: OrderListItem }) {
  orderDetailsId.value = row.item.id
  showOrderDetails.value = true
}

function fetchOrdersList() {
  return ordersStore.getOrdersList({ page: page.value, pageSize: pageSize.value })
}

const route = useRoute()
const router = useRouter()

const page = ref(normalizeNumber(route.query.page, 1))
const pageSize = ref(normalizeNumber(route.query.pageSize, 20))

const showOrderDetails = ref(false)
const orderDetailsId = ref('')

watch([page, pageSize], ([page, pageSize]) => {
  const currentQuery = {
    page: String(page),
    pageSize: String(pageSize),
  }

  if (route.query.page !== currentQuery.page || route.query.pageSize !== currentQuery.pageSize) {
    router.replace({
      query: {
        ...route.query,
        ...currentQuery,
      },
    })
    console.log('Changed route', currentQuery)
  }
})

const ordersStore = useOrdersListStore()

const headers = [
  { title: 'Name', key: 'content.name', sortable: false },
  { title: 'E-mail', key: 'content.email', sortable: false },
  {
    title: 'Date of Birth',
    key: 'content.dateOfBirth',
    value: (item: OrderListItem) => toFormattedDate(item.content.dateOfBirth),
    sortable: false,
  },
  {
    title: 'Created',
    key: 'createdAt',
    value: (item: OrderListItem) => toFormattedDateTime(item.createdAt),
    sortable: false,
  },
]
</script>

<template>
  <v-container flex fill-height>
    <div>
      <div>
        <div class="text-h2 my-4">Orders</div>
      </div>
    </div>
    <v-data-table-server
      :items="ordersStore.list"
      :headers="headers"
      :items-length="ordersStore.total"
      :loading="ordersStore.loading"
      :must-sort="false"
      :sort-by="[]"
      item-value="id"
      v-model:page="page"
      v-model:items-per-page="pageSize"
      @click:row="onRowClick"
      @update:options="fetchOrdersList"
    >
    </v-data-table-server>
    <v-row>
      <v-dialog v-model="showOrderDetails" max-width="600px">
        <OrderDetails :order-id="orderDetailsId" />
      </v-dialog>
    </v-row>
  </v-container>
</template>
