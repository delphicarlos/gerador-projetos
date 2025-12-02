export enum ImplementationStage {
    ContextInquiry = 1,
    Requirements = 2,
    UserStories = 3,
    TestScenarios = 4,
    LayoutGeneration = 5,
    Architecture = 6,
    CodingStrategy = 7,
    BranchCreation = 8,
    Coding = 9,
    UnitTests = 10,
    StressTest = 11,
    Completed = 12
}

export interface Implementation {
    id?: string;
    projectId: string;
    userId: string;
    title: string;
    description: string;
    currentStage: ImplementationStage;
    stageData: { [key: string]: any };
    chatHistory?: { role: 'user' | 'system', content: string, timestamp?: Date }[];
    createdAt: Date;
    updatedAt?: Date;
}
