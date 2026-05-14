<template>
  <AppShell>
    <view class="page">
      <view class="card">
        <view class="page-title">商品基础信息</view>
      </view>

      <view class="table-toolbar">
        <view class="table-filters">
          <text class="table-label">商品检索</text>
          <input v-model="keyword" class="table-input" placeholder="商品名称 / 批次号 / 销售商" />
          <button class="table-btn table-btn--primary" @click="applyFilter">查询</button>
        </view>
        <view class="table-action-group">
          <button class="table-btn table-btn--ghost" @click="resetKeyword">清空</button>
        </view>
      </view>

      <view class="table-panel">
        <view class="table-head product-table">
          <view>序号</view>
          <view>批次号</view>
          <view>商品名称</view>
          <view>销售商</view>
          <view>规格</view>
          <view>库存</view>
          <view>原料来源</view>
          <view class="ops-head">操作</view>
        </view>

        <view v-if="displayItems.length === 0" class="table-row product-table">
          <view>-</view>
          <view class="table-cell--strong">暂无可购买商品</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
        </view>

        <view v-for="(item, index) in displayItems" :key="item.id" class="table-row product-table">
          <view>{{ index + 1 }}</view>
          <view class="table-cell--strong">{{ item.productionBatchNumber }}</view>
          <view>{{ item.productName }}</view>
          <view>{{ item.sellerName }}（{{ item.sellerAccount }}）</view>
          <view>{{ item.productSpecification }}</view>
          <view>{{ item.quantity }}</view>
          <view>{{ item.sourceRawMaterialBatchNumber }}</view>
          <view class="table-ops">
            <button class="table-op-btn" @click="openDetail(item)">查看</button>
            <button class="table-op-btn table-op-btn--primary" @click="createOrder(item)">下单</button>
          </view>
        </view>
      </view>

      <view class="table-pagination">
        <view class="table-pagination-inner">
          <text>&lt;</text>
          <text class="table-pagination-current">1</text>
          <text>&gt;</text>
          <text>共 1 页</text>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { computed, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'

const items = ref([])
const keyword = ref('')
const filterKeyword = ref('')

const displayItems = computed(() => {
  const value = filterKeyword.value.trim()
  if (!value) return items.value
  return items.value.filter((item) =>
    item.productName?.includes(value) ||
    item.productionBatchNumber?.includes(value) ||
    item.sellerName?.includes(value) ||
    item.sellerAccount?.includes(value))
})

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = await request({ url: '/consumerorders/products' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载商品失败', icon: 'none' })
  }
}

function applyFilter() {
  filterKeyword.value = keyword.value.trim()
}

function resetKeyword() {
  keyword.value = ''
  filterKeyword.value = ''
}

function openDetail(item) {
  uni.navigateTo({ url: `/pages/consumer/product-detail?id=${item.id}` })
}

function createOrder(item) {
  const query = [
    `id=${encodeURIComponent(item.id || '')}`,
    `sellerUserId=${encodeURIComponent(item.sellerUserId || '')}`,
    `sellerAccount=${encodeURIComponent(item.sellerAccount || '')}`,
    `sellerName=${encodeURIComponent(item.sellerName || '')}`,
    `productionBatchNumber=${encodeURIComponent(item.productionBatchNumber || '')}`,
    `productName=${encodeURIComponent(item.productName || '')}`,
    `productSpecification=${encodeURIComponent(item.productSpecification || '')}`,
    `quantity=${encodeURIComponent(item.quantity ?? '')}`
  ].join('&')

  uni.navigateTo({ url: `/pages/consumer/order-create?${query}` })
}
</script>

<style lang="scss">
.product-table {
  grid-template-columns: 0.5fr 1.1fr 1fr 1.4fr 1fr 0.7fr 1.1fr 1.1fr;
}

.ops-head {
  justify-self: center;
}

.table-ops {
  justify-content: center;
  gap: 12rpx;
  flex-wrap: nowrap;
  width: fit-content;
  justify-self: center;
}

.table-op-btn--primary {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}
</style>
