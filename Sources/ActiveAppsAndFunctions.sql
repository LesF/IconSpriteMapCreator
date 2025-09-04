
SELECT IconName FROM
(
	SELECT ap.Icon as IconName
	FROM IDFRW_Application ap
	WHERE COALESCE(ap.Active,0) = 1
	-- AND ap.Patient = 1
	AND COALESCE(ap.ShowInTree,0) = 1

	UNION

	SELECT fn.Icon as IconName
	FROM [dbo].[Application_Function] af
	INNER JOIN IDFRW_Application ap ON af.ApplicationId = ap.ApplicationId
	INNER JOIN IDFRW_Function fn ON af.FunctionId = fn.FunctionId
	WHERE COALESCE(ap.Active,0) = 1
	AND COALESCE(ap.ShowInTree,0) = 1
	-- AND ap.Patient = 1
) icons
ORDER BY icons.IconName

