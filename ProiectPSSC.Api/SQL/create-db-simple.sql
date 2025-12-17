-- Baza de Date SIMPLIFICATĂ - Doar Order
-- Pentru testarea logicii business curente

CREATE DATABASE OrdersDB;
GO

USE OrdersDB;
GO

-- O singură tabelă pentru tracking comenzi
CREATE TABLE [dbo].[Order](
    [OrderId] [int] NOT NULL,  -- Nu mai e IDENTITY, vine din API
    [OrderName] [varchar](255) NOT NULL,
    [PlacementDate] [datetime] NOT NULL,
    [ValidationDate] [datetime] NULL,
    [InvoiceDate] [datetime] NULL,
    [ShipmentDate] [datetime] NULL,
    [Status] [varchar](50) NOT NULL,
    [CreatedAt] [datetime] NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Order] PRIMARY KEY CLUSTERED ([OrderId] ASC)
) ON [PRIMARY]
GO

-- Index pentru căutare rapidă
CREATE INDEX [IX_Order_Status] ON [dbo].[Order]([Status]);
CREATE INDEX [IX_Order_PlacementDate] ON [dbo].[Order]([PlacementDate]);
GO

PRINT 'Database OrdersDB created successfully!';
PRINT 'Table: Order';
PRINT 'Ready for testing!';
GO

