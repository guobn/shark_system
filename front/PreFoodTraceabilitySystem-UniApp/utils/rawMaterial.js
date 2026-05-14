export const rawMaterialStatusOptions = [
  { label: '待检', value: 1 },
  { label: '待核验', value: 2 },
  { label: '合格在库', value: 3 },
  { label: '已锁定', value: 4 },
  { label: '运输中', value: 5 },
  { label: '已售出', value: 6 }
]

export function getRawMaterialStatusText(value) {
  const target = rawMaterialStatusOptions.find((item) => item.value === value)
  return target ? target.label : '-'
}
