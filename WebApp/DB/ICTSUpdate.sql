USE [InsuranceCTS_LiveDB]
GO

/****** Object:  Table [dbo].[tblTechnicianGroupD_Temp]    Script Date: 04/18/2013 17:12:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tblTechnicianGroupD_Temp](
	[intGroupID] [int] NOT NULL,
	[intTechnicianID] [int] NULL
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[tblTechnicianGroupD_Temp]  WITH NOCHECK ADD  CONSTRAINT [FK_tblTechnicianGroupD_Temp_tblTechnicianGroupM] FOREIGN KEY([intGroupID])
REFERENCES [dbo].[tblTechnicianGroupM] ([intGroupID])
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[tblTechnicianGroupD_Temp] CHECK CONSTRAINT [FK_tblTechnicianGroupD_Temp_tblTechnicianGroupM]
GO

ALTER TABLE [dbo].[tblTechnicianGroupD_Temp]  WITH NOCHECK ADD  CONSTRAINT [FK_tblTechnicianGroupD_Temp_tblTechnicianM_Temp] FOREIGN KEY([intTechnicianID])
REFERENCES [dbo].[tblTechnicianM_Temp] ([intTechnicianID])
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[tblTechnicianGroupD_Temp] CHECK CONSTRAINT [FK_tblTechnicianGroupD_Temp_tblTechnicianM_Temp]
GO


