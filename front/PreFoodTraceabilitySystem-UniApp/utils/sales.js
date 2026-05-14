export const salesOrderStatusOptions = [
  { label: '待确认', value: 1 },
  { label: '已确认', value: 2 },
  { label: '已发货', value: 3 },
  { label: '已完成', value: 4 },
  { label: '已取消', value: 5 }
]

export function getSalesOrderStatusText(value) {
  const target = salesOrderStatusOptions.find((item) => item.value === value)
  return target ? target.label : '-'
}

export const consumerOrderStatusOptions = [
  { label: '待支付', value: 1 },
  { label: '已支付', value: 2 },
  { label: '已发货', value: 3 },
  { label: '已收货', value: 4 },
  { label: '已取消', value: 5 }
]

export function getConsumerOrderStatusText(value) {
  const target = consumerOrderStatusOptions.find((item) => item.value === value)
  return target ? target.label : '-'
}
