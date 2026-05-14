export const shipmentStatusOptions = [
  { label: '待发货', value: 1 },
  { label: '运输中', value: 2 },
  { label: '已签收', value: 3 }
]

export function getShipmentStatusText(value) {
  const target = shipmentStatusOptions.find((item) => item.value === value)
  return target ? target.label : '-'
}
