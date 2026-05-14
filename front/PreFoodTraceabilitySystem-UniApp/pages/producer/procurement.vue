<template>
  <AppShell>
    <view class="page procurement-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">原料采购信息</view>
          <view class="toolbar-title__sub">浏览可采购原料，并按需发起采购下单</view>
        </view>

        <view class="toolbar-panel">
          <view class="toolbar-filter">
            <view class="toolbar-label">原料检索</view>
            <input
              v-model="query.keyword"
              class="toolbar-input"
              placeholder="请输入批次号 / 原料名称 / 供应商 / 品种 / 类别"
            />
          </view>
          <view class="toolbar-actions">
            <button class="toolbar-btn toolbar-btn--primary" @click="applyQuery">查询</button>
            <button class="toolbar-btn toolbar-btn--ghost" @click="clearQuery">清空</button>
          </view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="section-title">可采购原料</view>
        <view class="table-panel">
          <view class="table-head producer-source-table">
            <view>批次号</view>
            <view>原料名称</view>
            <view>供应商</view>
            <view>品种</view>
            <view>类别</view>
            <view>数量</view>
            <view class="ops-head">操作</view>
          </view>

          <view v-if="displaySources.length === 0" class="table-row producer-source-table">
            <view class="table-cell--strong">暂无可采购原料</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view
            v-for="item in displaySources"
            :key="item.rawMaterialBatchId"
            class="table-row producer-source-table"
          >
            <view class="table-cell--strong">{{ item.batchNumber }}</view>
            <view>{{ item.name }}</view>
            <view>{{ item.supplierName }}</view>
            <view>{{ item.variety }}</view>
            <view>{{ item.category }}</view>
            <view>{{ item.currentQuantity }}</view>
            <view class="table-ops table-ops--single">
              <button class="table-op-btn table-op-btn--primary" @click="goCreateOrder(item)">
                采购下单
              </button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onShow } from '@dcloudio/uni-app'
import { computed, reactive, ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'

const sources = ref([])
const query = reactive({ keyword: '' })
const appliedKeyword = ref('')

const displaySources = computed(() => {
  const keyword = appliedKeyword.value.trim().toLowerCase()
  if (!keyword) {
    return sources.value
  }

  return sources.value.filter((item) =>
    String(item.batchNumber || '').toLowerCase().includes(keyword) ||
    String(item.name || '').toLowerCase().includes(keyword) ||
    String(item.supplierName || '').toLowerCase().includes(keyword) ||
    String(item.variety || '').toLowerCase().includes(keyword) ||
    String(item.category || '').toLowerCase().includes(keyword))
})

onShow(() => {
  loadSources()
})

async function loadSources() {
  try {
    sources.value = await request({ url: '/producerprocurement/sources' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载原料失败', icon: 'none' })
  }
}

function applyQuery() {
  appliedKeyword.value = query.keyword
}

function clearQuery() {
  query.keyword = ''
  appliedKeyword.value = ''
}

function goCreateOrder(item) {
  const query = [
    `supplierUserId=${encodeURIComponent(item.supplierUserId)}`,
    `rawMaterialBatchId=${encodeURIComponent(item.rawMaterialBatchId)}`,
    `supplierName=${encodeURIComponent(item.supplierName || '')}`,
    `batchNumber=${encodeURIComponent(item.batchNumber || '')}`,
    `name=${encodeURIComponent(item.name || '')}`,
    `specification=${encodeURIComponent(item.specification || '')}`,
    `currentQuantity=${encodeURIComponent(item.currentQuantity ?? '')}`,
    `inboundDate=${encodeURIComponent(item.inboundDate || '')}`,
    `harvestDate=${encodeURIComponent(item.harvestDate || '')}`,
    `shelfLife=${encodeURIComponent(item.shelfLife || '')}`
  ].join('&')

  uni.navigateTo({ url: `/pages/producer/purchase-order-create?${query}` })
}
</script>

<style lang="scss">
.procurement-page {
  padding: 12rpx 0 40rpx;
}

.business-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.business-card + .business-card {
  margin-top: 24rpx;
}

.business-card--toolbar {
  padding: 42rpx 46rpx 36rpx;
}

.toolbar-title__main {
  color: #18181b;
  font-size: 38rpx;
  font-weight: 700;
}

.toolbar-title__sub {
  margin-top: 10rpx;
  color: #71717a;
  font-size: 24rpx;
}

.toolbar-panel {
  margin-top: 34rpx;
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24rpx;
}

.toolbar-filter {
  flex: 1;
  min-width: 0;
}

.toolbar-label {
  margin-bottom: 14rpx;
  color: #3f3f46;
  font-size: 28rpx;
  font-weight: 600;
}

.toolbar-input {
  width: 100%;
  height: 76rpx;
  padding: 0 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
}

.toolbar-actions {
  display: flex;
  align-items: center;
  gap: 16rpx;
  flex-wrap: wrap;
}

.toolbar-btn {
  min-width: 148rpx;
  height: 76rpx;
  line-height: 76rpx;
  padding: 0 24rpx;
  border-radius: 10rpx;
  font-size: 28rpx;
  font-weight: 600;
}

.toolbar-btn--primary {
  background: #f97316;
  color: #ffffff;
}

.toolbar-btn--ghost {
  border: 2rpx solid #d4d4d8;
  background: #ffffff;
  color: #52525b;
}

.business-card--table {
  overflow: hidden;
  padding: 34rpx 0 0;
}

.section-title {
  padding: 0 36rpx 26rpx;
  color: #18181b;
  font-size: 32rpx;
  font-weight: 700;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.producer-source-table {
  grid-template-columns: 1.1fr 1fr 1.1fr 0.9fr 0.9fr 0.8fr 1fr;
}

.table-head,
.table-row {
  padding-left: 26rpx;
  padding-right: 26rpx;
}

.table-head {
  background: #fcfcfd;
}

.table-row {
  min-height: 100rpx;
}

.table-ops--single {
  justify-content: center;
  width: fit-content;
  justify-self: center;
}

.ops-head {
  justify-self: center;
}

.table-op-btn {
  min-width: 116rpx;
  height: 58rpx;
  line-height: 58rpx;
  padding: 0 16rpx;
  border-radius: 12rpx;
  font-size: 24rpx;
  text-align: center;
  margin: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.table-op-btn--primary {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}

@media screen and (max-width: 960px) {
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .toolbar-panel {
    flex-direction: column;
    align-items: stretch;
  }

  .toolbar-actions {
    width: 100%;
  }

  .toolbar-btn {
    flex: 1;
    min-width: 0;
  }

  .business-card--table {
    overflow-x: auto;
  }

  .producer-source-table {
    min-width: 980rpx;
  }
}
</style>
