export const roleMap = {
  1: '管理员',
  2: '消费者',
  3: '原料商',
  4: '生产商',
  5: '物流商',
  6: '销售商'
}

export const roleHomeMap = {
  1: '/pages/admin/raw-material-list',
  2: '/pages/consumer/products',
  3: '/pages/raw-material/list',
  4: '/pages/producer/procurement',
  5: '/pages/logistics/index',
  6: '/pages/seller/procurement'
}

export const menuList = [
  { label: '系统首页', icon: '首', url: '/pages/dashboard/index', roles: [1, 2, 3, 4, 5, 6] },
  { label: '原料列表', icon: '原', url: '/pages/admin/raw-material-list', roles: [1] },
  { label: '原料审核', icon: '审', url: '/pages/admin/raw-material-audits', roles: [1] },
  { label: '产品审核', icon: '核', url: '/pages/admin/product-audits', roles: [1] },
  { label: '产品列表', icon: '品', url: '/pages/admin/product-list', roles: [1] },
  { label: '商品浏览', icon: '购', url: '/pages/consumer/products', roles: [2] },
  { label: '我的订单', icon: '单', url: '/pages/consumer/orders', roles: [2] },
  { label: '溯源查询', icon: '溯', url: '/pages/consumer/trace', roles: [2] },
  { label: '原料台账', icon: '原', url: '/pages/raw-material/list', roles: [3] },
  { label: '供应订单', icon: '供', url: '/pages/supplier/orders', roles: [3] },
  { label: '物流记录', icon: '运', url: '/pages/supplier/shipments', roles: [3] },
  { label: '原料采购', icon: '采', url: '/pages/producer/procurement', roles: [4] },
  { label: '采购订单', icon: '单', url: '/pages/producer/purchase-orders', roles: [4] },
  { label: '原料仓库', icon: '库', url: '/pages/producer/warehouse', roles: [4] },
  { label: '生产批次', icon: '批', url: '/pages/production/batches', roles: [4] },
  { label: '成品库存', icon: '库', url: '/pages/production/stock', roles: [4] },
  { label: '销售订单', icon: '销', url: '/pages/producer/sales-orders', roles: [4] },
  { label: '物流信息', icon: '运', url: '/pages/logistics/index', roles: [5] },
  { label: '商品采购', icon: '采', url: '/pages/seller/procurement', roles: [6] },
  { label: '采购订单', icon: '单', url: '/pages/seller/purchase-orders', roles: [6] },
  { label: '销售仓库', icon: '库', url: '/pages/seller/warehouse', roles: [6] },
  { label: '消费者订单', icon: '单', url: '/pages/seller/consumer-orders', roles: [6] }
]
