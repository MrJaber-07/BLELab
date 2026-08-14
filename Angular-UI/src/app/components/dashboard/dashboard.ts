import { Component, OnInit, inject, ChangeDetectorRef, ViewChild, ElementRef, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Chart, registerables } from 'chart.js';
import { LabAnalyticsService, LabResult, WeatherData } from '../../services/lab-analytics';

Chart.register(...registerables);

export interface EditableLabResult extends LabResult {
  isEditing?: boolean;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.css']
})
export class DashboardComponent implements OnInit, AfterViewInit {
  private labService = inject(LabAnalyticsService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  @ViewChild('regionChart') regionChartRef!: ElementRef<HTMLCanvasElement>;
  private chartInstance: Chart | null = null;

  results: EditableLabResult[] = [];
  weather: WeatherData | null = null;
  
  searchTerm = '';
  selectedStatusFilter = 'All';
  statuses: string[] = ['Pending', 'Validated', 'Failed'];

  // Pagination State
  currentPage = 1;
  pageSize = 50;

  // Modal States
  isModalOpen = false;
  isSubmitting = false; 

  // Detail Modal State & Live Weather Telemetry
  selectedDetailItem: EditableLabResult | null = null;
  isDetailModalOpen = false;
  modalWeather: WeatherData | null = null;
  isModalWeatherLoading = false;

  // Delete Modal State
  isDeleteModalOpen = false;
  sampleToDeleteId: number | null = null;
  
  newSample: LabResult = {
    sampleName: '',
    phLevel: 7.0,
    labLocation: '',
    validationStatus: 'Pending'
  };

  ngOnInit(): void {
    this.loadLabResults();
    this.loadWeather('New Delhi');
  }

  ngAfterViewInit(): void {}

  loadLabResults(): void {
    this.labService.getLabResults().subscribe({
      next: (data) => {
        this.results = data.map(item => ({ ...item, isEditing: false }));
        this.cdr.detectChanges(); 
        this.renderChart();
      },
      error: (err) => console.error('Error fetching lab results:', err)
    });
  }

  loadWeather(location: string): void {
    this.labService.getEnvironment(location).subscribe({
      next: (data) => { 
        this.weather = data; 
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching weather:', err)
    });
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

  renderChart(): void {
    if (!this.regionChartRef) return;

    const regionCounts: { [key: string]: number } = {
      'North Zone': 0,
      'West Zone': 0,
      'South Zone': 0,
      'East Zone': 0,
      'Central Hub': 0
    };

    this.results.forEach(item => {
      const zone = this.getRegion(item.labLocation);
      if (regionCounts[zone] !== undefined) {
        regionCounts[zone]++;
      } else {
        regionCounts['Central Hub']++;
      }
    });

    const labels = Object.keys(regionCounts);
    const dataValues = Object.values(regionCounts);

    if (this.chartInstance) {
      this.chartInstance.destroy();
    }

    const ctx = this.regionChartRef.nativeElement.getContext('2d');
    if (!ctx) return;

    this.chartInstance = new Chart(ctx, {
      type: 'bar',
      data: {
        labels: labels,
        datasets: [{
          label: 'Active Samples',
          data: dataValues,
          backgroundColor: [
            'rgba(59, 130, 246, 0.8)',
            'rgba(16, 185, 129, 0.8)',
            'rgba(245, 158, 11, 0.8)',
            'rgba(139, 92, 246, 0.8)',
            'rgba(100, 116, 139, 0.8)'
          ],
          borderColor: [
            'rgb(37, 99, 235)',
            'rgb(5, 150, 105)',
            'rgb(217, 119, 6)',
            'rgb(124, 58, 237)',
            'rgb(71, 85, 105)'
          ],
          borderWidth: 1,
          borderRadius: 6
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            backgroundColor: '#0f172a',
            titleFont: { size: 13 },
            bodyFont: { size: 12 },
            padding: 10,
            cornerRadius: 6
          }
        },
        scales: {
          y: {
            beginAtZero: true,
            ticks: { stepSize: 1 },
            grid: { color: '#f1f5f9' }
          },
          x: {
            grid: { display: false }
          }
        }
      }
    });
  }

  goToAnalysis(): void {
    this.router.navigate(['/analysis']);
  }

  logout(): void {
    localStorage.clear();
    sessionStorage.clear();
    this.router.navigate(['/logout-success']);
  }

  exportToCSV(): void {
    const dataToExport = this.filteredResults;
    if (dataToExport.length === 0) {
      alert('No data available to export.');
      return;
    }

    const headers = ['Sample ID', 'Sample Name', 'pH Level', 'Lab Location', 'Region', 'Validation Status'];
    
    const csvRows = dataToExport.map(item => [
      item.id ?? '',
      `"${(item.sampleName || '').replace(/"/g, '""')}"`,
      item.phLevel ?? '',
      `"${(item.labLocation || '').replace(/"/g, '""')}"`,
      `"${this.getRegion(item.labLocation)}"`,
      `"${item.validationStatus || ''}"`
    ]);

    const csvContent = [
      headers.join(','),
      ...csvRows.map(row => row.join(','))
    ].join('\n');

    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.setAttribute('href', url);
    link.setAttribute('download', `Lab_Samples_Report_${new Date().toISOString().slice(0, 10)}.csv`);
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }

  onFileSelected(event: any): void {
    const file: File = event.target.files[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = (e: any) => {
      const csvText = e.target.result;
      this.processCSVBulkInsert(csvText);
    };
    reader.readAsText(file);
    event.target.value = '';
  }

  processCSVBulkInsert(csvText: string): void {
    const lines = csvText.split('\n').filter(line => line.trim() !== '');
    if (lines.length <= 1) {
      alert('The CSV file is empty or missing data rows.');
      return;
    }

    const dataRows = lines.slice(1);
    let importedCount = 0;

    dataRows.forEach((line, index) => {
      const cols = line.split(/,(?=(?:(?:[^"]*"){2})*[^"]*$)/);
      
      if (cols.length >= 3) {
        const sampleName = cols[1] ? cols[1].replace(/^"|"$/g, '').trim() : `Imported Sample ${index + 1}`;
        const phLevel = cols[2] ? parseFloat(cols[2]) : 7.0;
        const labLocation = cols[3] ? cols[3].replace(/^"|"$/g, '').trim() : 'New Delhi';
        const validationStatus = cols[5] ? cols[5].replace(/^"|"$/g, '').trim() : 'Pending';

        const newRecord: LabResult = {
          sampleName,
          phLevel: isNaN(phLevel) ? 7.0 : phLevel,
          labLocation,
          validationStatus: ['Pending', 'Validated', 'Failed'].includes(validationStatus) ? validationStatus : 'Pending'
        };

        this.labService.createLabResult(newRecord).subscribe({
          next: (createdItem) => {
            this.results.unshift({ ...createdItem, isEditing: false });
            importedCount++;
            this.renderChart();
            this.cdr.detectChanges();
          },
          error: (err) => console.error(`Error bulk inserting row ${index + 1}:`, err)
        });
      }
    });

    alert(`Bulk insert processed for ${dataRows.length} rows from CSV.`);
  }

  get filteredResults(): EditableLabResult[] {
    return this.results.filter(item => {
      const search = this.searchTerm ? this.searchTerm.toLowerCase() : '';

      const matchesSearch = 
        (item.sampleName && item.sampleName.toLowerCase().includes(search)) ||
        (item.labLocation && item.labLocation.toLowerCase().includes(search)) ||
        (this.getRegion(item.labLocation).toLowerCase().includes(search)) ||
        (item.id !== undefined && item.id.toString().includes(search));

      const matchesStatus = 
        this.selectedStatusFilter === 'All' || 
        (item.validationStatus && item.validationStatus.toLowerCase() === this.selectedStatusFilter.toLowerCase());

      return matchesSearch && matchesStatus;
    });
  }

  get paginatedResults(): EditableLabResult[] {
    const startIndex = (this.currentPage - 1) * this.pageSize;
    return this.filteredResults.slice(startIndex, startIndex + this.pageSize);
  }

  get pageStart(): number {
    return this.filteredResults.length === 0 ? 0 : (this.currentPage - 1) * this.pageSize + 1;
  }

  get pageEnd(): number {
    return Math.min(this.currentPage * this.pageSize, this.filteredResults.length);
  }

  nextPage(): void {
    if (this.pageEnd < this.filteredResults.length) {
      this.currentPage++;
    }
  }

  prevPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  toggleEdit(item: EditableLabResult): void {
    item.isEditing = !item.isEditing;
  }

  saveStatus(item: EditableLabResult): void {
    if (item.id !== undefined) {
      this.labService.updateStatus(item.id, item.validationStatus).subscribe({
        next: () => { item.isEditing = false; },
        error: (err) => console.error('Error updating status:', err)
      });
    }
  }

  confirmDelete(id?: number): void {
    if (!id) return;
    this.sampleToDeleteId = id;
    this.isDeleteModalOpen = true;
  }

  closeDeleteModal(): void {
    this.isDeleteModalOpen = false;
    this.sampleToDeleteId = null;
  }

  // Add this property to your class
isDownloading = false;

// Add this method
downloadPdf(id?: number): void {
  if (!id) return;
  this.isDownloading = true;

  this.labService.downloadPdfReport(id).subscribe({
    next: (blob: Blob) => {
      // Create a temporary link to download the file
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = `Lab_Report_Sample_${id}.pdf`;
      link.click();
      
      // Cleanup
      window.URL.revokeObjectURL(url);
      this.isDownloading = false;
    },
    error: (err) => {
      console.error('Download failed:', err);
      this.isDownloading = false;
      alert('Error: Could not generate PDF. Check the browser console.');
    }
  });
}
  executeDelete(): void {
    if (this.sampleToDeleteId === null) return;

    this.labService.deleteLabResult(this.sampleToDeleteId).subscribe({
      next: () => {
        this.results = this.results.filter(item => item.id !== this.sampleToDeleteId);
        if (this.paginatedResults.length === 0 && this.currentPage > 1) {
          this.currentPage--;
        }
        this.closeDeleteModal();
        this.renderChart();
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error deleting sample:', err);
        this.closeDeleteModal();
      }
    });
  }

  openModal(): void {
    this.isModalOpen = true;
  }

  closeModal(): void {
    this.isModalOpen = false;
    this.isSubmitting = false;
    this.newSample = {
      sampleName: '',
      phLevel: 7.0,
      labLocation: '',
      validationStatus: 'Pending'
    };
  }

  openDetailModal(item: EditableLabResult): void {
    this.selectedDetailItem = item;
    this.isDetailModalOpen = true;
    this.modalWeather = null;
    this.isModalWeatherLoading = false;

    if (item.labLocation) {
      this.isModalWeatherLoading = true;

      const safetyTimer = setTimeout(() => {
        if (this.isModalWeatherLoading) {
          this.isModalWeatherLoading = false;
          this.cdr.detectChanges();
        }
      }, 8000);

      this.labService.getEnvironment(item.labLocation).subscribe({
        next: (data) => {
          clearTimeout(safetyTimer);
          this.modalWeather = data;
          this.isModalWeatherLoading = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          clearTimeout(safetyTimer);
          console.error('Error fetching modal weather:', err);
          this.modalWeather = null;
          this.isModalWeatherLoading = false;
          this.cdr.detectChanges();
        }
      });
    }
  }

  closeDetailModal(): void {
    this.isDetailModalOpen = false;
    this.selectedDetailItem = null;
    this.modalWeather = null;
  }

  addSample(): void {
    if (!this.newSample.sampleName.trim() || this.isSubmitting) return;

    this.isSubmitting = true;

    this.labService.createLabResult(this.newSample).subscribe({
      next: (createdItem) => {
        this.results.unshift({ ...createdItem, isEditing: false });
        this.isSubmitting = false;
        this.closeModal();
        this.renderChart();
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error creating sample:', err);
        this.isSubmitting = false;
      }
    });
  }
}