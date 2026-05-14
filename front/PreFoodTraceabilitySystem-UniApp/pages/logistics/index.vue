<template>
  <AppShell>
    <view class="page logistics-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">物流批次信息</view>
          <view class="toolbar-title__sub">查看物流任务、运输状态与批次流转信息，并支持按关键字查询。</view>
        </view>

        <view class="toolbar-panel">
          <view class="toolbar-filter">
            <view class="toolbar-label">物流检索</view>
            <input
              v-model="keyword"
              class="toolbar-input"
              placeholder="订单号 / 物流单号 / 批次号 / 物流阶段"
            />
          </view>
          <view class="toolbar-actions">
            <button class="toolbar-btn toolbar-btn--primary" @click="applyFilter">查询</button>
            <button class="toolbar-btn toolbar-btn--ghost" @click="resetKeyword">清空</button>
          </view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="section-title">物流任务列表</view>
        <view class="table-panel">
          <view class="table-head logistics-table">
            <view>序号</view>
            <view>订单号</view>
            <view>物流阶段</view>
            <view>批次号</view>
            <view>发货方</view>
            <view>收货方</view>
            <view>物流单号</view>
            <view>状态</view>
            <view>发货时间</view>
            <view class="logistics-table__ops-head">操作</view>
          </view>

          <view v-if="displayItems.length === 0" class="table-row logistics-table">
            <view>-</view>
            <view class="table-cell--strong">暂无物流任务</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="(item, index) in displayItems" :key="item.stageType + item.id" class="table-row logistics-table">
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.orderNumber }}</view>
            <view>{{ item.stageName }}</view>
            <view>{{ item.batchNumber }}</view>
            <view>{{ item.fromAccount }}</view>
            <view>{{ item.toAccount }}</view>
            <view>{{ item.logisticsNumber }}</view>
            <view>{{ getShipmentStatusText(item.status) }}</view>
            <view>{{ formatDate(item.shippedAt) }}</view>
            <view class="table-ops">
              <button class="table-op-btn" @click="goDetail(item)">查看</button>
            </view>
          </view>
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
import { getShipmentStatusText } from '../../utils/shipment'

const items = ref([])
const keyword = ref('')
const filterKeyword = ref('')

const displayItems = computed(() => {
  const value = filterKeyword.value.trim()
  if (!value) {
    return items.value
  }

  return items.value.filter((item) =>
    item.orderNumber?.includes(value) ||
    item.logisticsNumber?.includes(value) ||
    item.batchNumber?.includes(value) ||
    item.stageName?.includes(value))
})

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = await request({ url: '/logistics/shipments' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载物流信息失败', icon: 'none' })
  }
}

function applyFilter() {
  filterKeyword.value = keyword.value.trim()
}

function resetKeyword() {
  keyword.value = ''
  filterKeyword.value = ''
}

function formatDate(value) {
  return value ? value.replace('T', ' ').slice(0, 19) : '-'
}

function goDetail(item) {
  uni.navigateTo({ url: `/pages/logistics/detail?id=${item.id}&stageType=${item.stageType}` })
}
</script>

<style lang="scss">
.logistics-page {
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

.logistics-table {
  grid-template-columns: 0.45fr 1fr 0.9fr 1fr 0.85fr 0.85fr 1fr 0.75fr 1.1fr 0.7fr;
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

.logistics-table__ops-head {
  justify-self: center;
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

  .logistics-table {
    min-width: 1460rpx;
  }
}
</style>
