<template>
  <AppShell>
    <view class="page">
      <view class="card">
        <view class="page-title">销售商仓库信息</view>
      </view>

      <view class="table-toolbar">
        <view class="table-filters">
          <text class="table-label">库存检索</text>
          <input v-model="keyword" class="table-input" placeholder="批次号 / 商品名称" />
          <button class="table-btn table-btn--primary" @click="applyFilter">查询</button>
        </view>
        <view class="table-action-group">
          <button class="table-btn table-btn--ghost" @click="resetKeyword">清空</button>
        </view>
      </view>

      <view class="table-panel">
        <view class="table-head seller-warehouse-table">
          <view>序号</view>
          <view>批次号</view>
          <view>商品名称</view>
          <view>规格</view>
          <view>库存数量</view>
          <view>原料来源</view>
          <view>入库时间</view>
          <view class="ops-head">操作</view>
        </view>

        <view v-if="displayItems.length === 0" class="table-row seller-warehouse-table">
          <view>-</view>
          <view class="table-cell--strong">暂无库存数据</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
        </view>

        <view v-for="(item, index) in displayItems" :key="item.id" class="table-row seller-warehouse-table">
          <view>{{ index + 1 }}</view>
          <view class="table-cell--strong">{{ item.productionBatchNumber }}</view>
          <view>{{ item.productName }}</view>
          <view>{{ item.productSpecification }}</view>
          <view>{{ item.quantity }}</view>
          <view>{{ item.sourceRawMaterialBatchNumber }}</view>
          <view>{{ formatDate(item.receivedAt) }}</view>
          <view class="table-ops table-ops--single">
            <button class="table-op-btn table-op-btn--primary" @click="showDetail(item)">查看</button>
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
    item.productionBatchNumber?.includes(value) ||
    item.productName?.includes(value) ||
    item.productSpecification?.includes(value))
})

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = await request({ url: '/sellerwarehouse/products' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载仓库失败', icon: 'none' })
  }
}

function applyFilter() {
  filterKeyword.value = keyword.value.trim()
}

function resetKeyword() {
  keyword.value = ''
  filterKeyword.value = ''
}

function showDetail(item) {
  uni.navigateTo({ url: `/pages/seller/warehouse-detail?id=${item.id}` })
}

function formatDate(value) {
  return value ? String(value).replace('T', ' ').slice(0, 19) : '-'
}
</script>

<style lang="scss">
.seller-warehouse-table {
  grid-template-columns: 0.5fr 1.2fr 1.2fr 1fr 0.8fr 1.2fr 1.2fr 0.85fr;
}

.ops-head {
  justify-self: center;
}

.table-ops--single {
  justify-content: center;
  width: fit-content;
  justify-self: center;
}

.table-op-btn--primary {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}
</style>
