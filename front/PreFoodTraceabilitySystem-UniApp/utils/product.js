export const productStatusOptions = [
  { label: '待生产', value: 1 },
  { label: '生产中', value: 2 },
  { label: '待核验', value: 3 },
  { label: '合格入库', value: 4 },
  { label: '审核未通过', value: 5 },
  { label: '已锁定', value: 6 },
  { label: '运输中', value: 7 },
  { label: '已售出', value: 8 }
]

export function getProductStatusText(value) {
  if (value === 1) return '待生产'
  if (value === 2) return '生产中'
  if (value === 3) return '待核验'
  if (value === 4) return '合格入库'
  if (value === 5) return '审核未通过'
  if (value === 6) return '已锁定'
  if (value === 7) return '运输中'
  if (value === 8) return '已售出'
  return '-'
}
