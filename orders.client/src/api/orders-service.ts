import api from "./api-v1-config";
import type { Order, OrderContent } from "@/domain/order";

export type PagedQuery<T extends object = object> = T & {
  page?: number,
  pageSize?: number,
}

export type PagedResult<TItem> = {
  items: TItem[],
  total: number,
}

export interface OrderListItem {
  id: string,
  content: OrderContent
  createdAt: string,
}

export interface CreateOrderModel {
  content: OrderContent,
  files: string[]
}

export function listOrders(model: PagedQuery = {}) {
  return api.get<PagedResult<OrderListItem>>('order', { params: model, headers: {} });
}

export function createOrder(order: CreateOrderModel) {
  return api.post<{ id: string }>('order', order);
}

export function getOrderDetails(id: string) {
  return api.get<Order>(`order/${encodeURIComponent(id)}`);
}
