#include "Resources.Designer.h"

namespace Tetris
{
	namespace Properties
	{

		Resources::Resources()
		{
		}

		const System::Resources::ResourceManager &Resources::getResourceManager() const
		{
			if ((resourceMan == 0))
			{
				System::Resources::ResourceManager *temp = new System::Resources::ResourceManager("Tetris.Properties.Resources", Resources::typeid::Assembly);
				resourceMan = temp;
			}
			return resourceMan;
		}

		const System::Globalization::CultureInfo &Resources::getCulture() const
		{
			return resourceCulture;
		}

		void Resources::setCulture(const System::Globalization::CultureInfo &value)
		{
			resourceCulture = value;
		}
	}
}
