
 CREATE OR ALTER PROCEDURE usp_GetBooksForBorecco
  AS
  BEGIN
	CREATE TABLE #temp_results(
		BookId uniqueidentifier,
		Title varchar(2000),
		Description varchar(6000),
		NumberOfPages bigint,
		AuthorsNames varchar(2000),
		CategoriesNames varchar(2000)
	);

	INSERT INTO #temp_results (BookId, Title, Description, NumberOfPages)
	SELECT Id, Title, Description, NumberOfPages
	FROM Books;

	UPDATE r 
	SET r.AuthorsNames = agg.AuthorsNames
	FROM 
	#temp_results r 
	JOIN (
		SELECT 
			ba.BookId,
			STRING_AGG(a.Name, ',') as AuthorsNames
		FROM
		BookAuthors ba 
		JOIN Authors a on ba.AuthorId = a.Id
		GROUP BY ba.BookId
	) agg on r.BookId = agg.BookId

	UPDATE r 
	SET r.CategoriesNames = agg.CategoriesNames
	FROM 
	#temp_results r 
	JOIN (
		SELECT 
			ba.BookId,
			STRING_AGG(c.Name, ',') as CategoriesNames
		FROM
		BookCategories ba 
		JOIN Categories c on ba.CategoryId = c.Id
		GROUP BY ba.BookId
	) agg on r.BookId = agg.BookId

	SELECT
		Title,
		Description,
		NumberOfPages,
		ISNULL(AuthorsNames, '-'),
		ISNULL(CategoriesNames, '')
	FROM #temp_results

	DROP TABLE #temp_results;
  END