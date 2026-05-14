export const purchaseOrderStatusOptions = [
  { label: '待确认', value: 1 },
  { label: '已确认', value: 2 },
  { label: '已发货', value: 3 },
  { label: '已完成', value: 4 },
  { label: '已取消', value: 5 }
]

export function getPurchaseOrderStatusText(value) {
  const target = purchaseOrderStatusOptions.find((item) => item.value === value)
  return target ? target.label : '-'
}
