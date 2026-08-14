import { Component, OnInit, inject, ChangeDetectorRef, ViewChild, ElementRef, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; // Required for checkboxes
import { Router, RouterLink } from '@angular/router';
import { Chart, registerables } from 'chart.js';
import { LabAnalyticsService, LabResult } from '../../services/lab-analytics';

Chart.register(...registerables);

@Component({
  selector: 'app-analysis',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule], // Added FormsModule here
  templateUrl: './analysis.html',
  styleUrls: ['./analysis.css']
})
export class AnalysisComponent implements OnInit, AfterViewInit {
  private labService = inject(LabAnalyticsService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  @ViewChild('statusChart') statusChartRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('phChart') phChartRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('regionChart') regionChartRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('phRangeChart') phRangeChartRef!: ElementRef<HTMLCanvasElement>;

  private statusChartInstance: Chart | null = null;
  private phChartInstance: Chart | null = null;
  private regionChartInstance: Chart | null = null;
  private phRangeChartInstance: Chart | null = null;

  results: LabResult[] = [];
  totalSamples = 0;
  validatedCount = 0;
  pendingCount = 0;
  failedCount = 0;
  avgPh = 0;

  // --- PDF Export Modal & Checkbox Selection States ---
  isDownloadModalOpen = false;
  includeKpis = true;
  includeStatusChart = true;
  includePhChart = true;
  includeRegionChart = true;
  includePhRangeChart = true;

  ngOnInit(): void {
    this.loadData();
  }

  ngAfterViewInit(): void {}

  openDownloadModal(): void {
    this.isDownloadModalOpen = true;
  }

  closeDownloadModal(): void {
    this.isDownloadModalOpen = false;
  }

  confirmAndPrintPdf(): void {
    this.closeDownloadModal();
    // Allow view bindings to update visibility before triggering print dialog
    setTimeout(() => {
      window.print();
    }, 300);
  }

  loadData(): void {
    this.labService.getLabResults().subscribe({
      next: (data) => {
        this.results = data;
        this.computeMetrics();
        this.cdr.detectChanges();
        this.renderCharts();
      },
      error: (err) => console.error('Error loading analysis data:', err)
    });
  }

  computeMetrics(): void {
    this.totalSamples = this.results.length;
    if (this.totalSamples === 0) return;

    this.validatedCount = this.results.filter(r => r.validationStatus?.toLowerCase() === 'validated').length;
    this.pendingCount = this.results.filter(r => r.validationStatus?.toLowerCase() === 'pending').length;
    this.failedCount = this.results.filter(r => r.validationStatus?.toLowerCase() === 'failed' || r.validationStatus?.toLowerCase() === 'rejected').length;

    const totalPh = this.results.reduce((acc, curr) => acc + (curr.phLevel || 0), 0);
    this.avgPh = Number((totalPh / this.totalSamples).toFixed(2));
  }

  getRegion(location?: string): string {
    if (!location) return 'Central Hub';
    const loc = location.trim().toLowerCase();
    if (loc.includes('delhi')) return 'North Zone';
    if (loc.includes('mumbai') || loc.includes('pune')) return 'West Zone';
    if (loc.includes('bangalore') || loc.includes('chennai')) return 'South Zone';
    if (loc.includes('kolkata')) return 'East Zone';
    return 'Central Hub';
  }

  renderCharts(): void {
    // 1. Validation Status Doughnut Chart
    if (this.statusChartRef) {
      if (this.statusChartInstance) this.statusChartInstance.destroy();
      const ctx1 = this.statusChartRef.nativeElement.getContext('2d');
      if (ctx1) {
        this.statusChartInstance = new Chart(ctx1, {
          type: 'doughnut',
          data: {
            labels: ['Validated', 'Pending', 'Failed'],
            datasets: [{
              data: [this.validatedCount, this.pendingCount, this.failedCount],
              backgroundColor: ['#10b981', '#f59e0b', '#ef4444'],
              borderWidth: 0
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { position: 'bottom' } }
          }
        });
      }
    }

    // 2. pH Level Trend Line Chart
    if (this.phChartRef) {
      if (this.phChartInstance) this.phChartInstance.destroy();
      const ctx2 = this.phChartRef.nativeElement.getContext('2d');
      if (ctx2) {
        const sampleNames = this.results.slice(0, 10).map(r => r.sampleName || 'Sample');
        const phLevels = this.results.slice(0, 10).map(r => r.phLevel || 0);

        this.phChartInstance = new Chart(ctx2, {
          type: 'line',
          data: {
            labels: sampleNames,
            datasets: [{
              label: 'pH Level',
              data: phLevels,
              borderColor: '#3b82f6',
              backgroundColor: 'rgba(59, 130, 246, 0.1)',
              fill: true,
              tension: 0.3
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            scales: { y: { beginAtZero: true, max: 14 } }
          }
        });
      }
    }

    // 3. Regional Zone Distribution Bar Chart
    if (this.regionChartRef) {
      if (this.regionChartInstance) this.regionChartInstance.destroy();
      const ctx3 = this.regionChartRef.nativeElement.getContext('2d');
      if (ctx3) {
        const regionCounts: { [key: string]: number } = {
          'North Zone': 0,
          'West Zone': 0,
          'South Zone': 0,
          'East Zone': 0,
          'Central Hub': 0
        };

        this.results.forEach(item => {
          const zone = this.getRegion(item.labLocation);
          if (regionCounts[zone] !== undefined) regionCounts[zone]++;
          else regionCounts['Central Hub']++;
        });

        this.regionChartInstance = new Chart(ctx3, {
          type: 'bar',
          data: {
            labels: Object.keys(regionCounts),
            datasets: [{
              label: 'Samples per Zone',
              data: Object.values(regionCounts),
              backgroundColor: '#6366f1',
              borderRadius: 6
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            scales: { y: { beginAtZero: true, ticks: { stepSize: 1 } } }
          }
        });
      }
    }

    // 4. pH Classification Breakdown
    if (this.phRangeChartRef) {
      if (this.phRangeChartInstance) this.phRangeChartInstance.destroy();
      const ctx4 = this.phRangeChartRef.nativeElement.getContext('2d');
      if (ctx4) {
        let acidic = 0, neutral = 0, alkaline = 0;
        this.results.forEach(r => {
          const ph = r.phLevel || 7;
          if (ph < 6.5) acidic++;
          else if (ph <= 7.5) neutral++;
          else alkaline++;
        });

        this.phRangeChartInstance = new Chart(ctx4, {
          type: 'polarArea',
          data: {
            labels: ['Acidic (< 6.5)', 'Neutral (6.5-7.5)', 'Alkaline (> 7.5)'],
            datasets: [{
              data: [acidic, neutral, alkaline],
              backgroundColor: ['rgba(239, 68, 68, 0.7)', 'rgba(59, 130, 246, 0.7)', 'rgba(16, 185, 129, 0.7)']
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { position: 'bottom' } }
          }
        });
      }
    }
  }
}