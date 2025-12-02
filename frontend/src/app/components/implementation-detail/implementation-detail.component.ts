import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ImplementationService } from '../../services/implementation.service';
import { Implementation, ImplementationStage } from '../../models/implementation';
import { FormsModule } from '@angular/forms';

import { MarkdownModule } from 'ngx-markdown';

@Component({
  selector: 'app-implementation-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, MarkdownModule],
  templateUrl: './implementation-detail.component.html',
  styleUrl: './implementation-detail.component.css'
})
export class ImplementationDetailComponent implements OnInit {
  implementation: Implementation | null = null;
  ImplementationStage = ImplementationStage;
  stages = Object.values(ImplementationStage).filter(value => typeof value === 'number') as number[];

  // Chat variables for Stage 1
  chatMessage: string = '';
  chatHistory: { role: 'user' | 'system', content: string }[] = [];

  constructor(
    private route: ActivatedRoute,
    private implementationService: ImplementationService
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadImplementation(id);
    }
  }

  loadImplementation(id: string) {
    this.implementationService.getImplementation(id).subscribe(data => {
      this.implementation = data;
      // Load chat history if available
      if (data.chatHistory) {
        this.chatHistory = data.chatHistory;
      }
    });
  }

  getStageName(stage: number): string {
    return ImplementationStage[stage];
  }

  isStageActive(stage: number): boolean {
    return this.implementation ? this.implementation.currentStage === stage : false;
  }

  isStageCompleted(stage: number): boolean {
    return this.implementation ? this.implementation.currentStage > stage : false;
  }

  advanceStage() {
    if (this.implementation && this.implementation.currentStage < ImplementationStage.Completed) {
      this.implementationService.advanceStage(this.implementation.id!)
        .subscribe(() => {
          this.loadImplementation(this.implementation!.id!);
        });
    }
  }

  regressStage() {
    if (this.implementation && this.implementation.currentStage > ImplementationStage.ContextInquiry) {
      this.implementationService.regressStage(this.implementation.id!)
        .subscribe(() => {
          this.loadImplementation(this.implementation!.id!);
        });
    }
  }

  onEnter(event: any) {
    if (!event.shiftKey) {
      event.preventDefault();
      this.sendMessage();
    }
  }

  sendMessage() {
    if (this.chatMessage.trim() && this.implementation) {
      const userMsg = this.chatMessage;
      this.chatHistory.push({ role: 'user', content: userMsg });
      this.chatMessage = '';

      this.implementationService.chat(this.implementation.id!, userMsg).subscribe({
        next: (res) => {
          this.chatHistory.push({ role: 'system', content: res.response });
        },
        error: (err) => {
          console.error('Chat error', err);
          this.chatHistory.push({ role: 'system', content: 'Erro ao comunicar com o assistente.' });
        }
      });
    }
  }
}
